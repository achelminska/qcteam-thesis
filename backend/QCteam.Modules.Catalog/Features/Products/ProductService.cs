using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products;

public class ProductService : IProductService
{
    private readonly IAppDbContext _db;

    public ProductService(IAppDbContext db) => _db = db;

    public async Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken ct)
    {
        var articleId = request.ArticleId.Trim();

        var categoryError = await CheckCategoryAsync(request.CategoryId, ct);
        if (categoryError is not null)
            return categoryError;

        if (await ArticleIdExistsAsync(articleId, null, ct))
            return Error.Conflict("article_id_taken", "Produkt z takim numerem artykułu już istnieje.");

        var product = new Product();
        Apply(product, request, articleId);

        _db.Set<Product>().Add(product);
        await _db.SaveChangesAsync(ct);

        return ToResponse(product);
    }

    public async Task<Result<ProductResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var product = await _db.Set<Product>().FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return Error.NotFound("product_not_found", "Nie ma takiego produktu.");

        return ToResponse(product);
    }

    public async Task<Result<List<ProductResponse>>> ListAsync(string? search, bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<Product>().AsNoTracking();

        // domyślnie tylko aktywne; nieaktywne (dezaktywowane) są widoczne na życzenie
        if (!includeInactive)
            query = query.Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                (p.ArticleId + " " + p.Name + " " + p.BarcodeCu + " " + p.BarcodeTu)
                .ToLower().Contains(term));
        }

        var products = await query.OrderBy(p => p.Name).ToListAsync(ct);

        return products.Select(ToResponse).ToList();
    }

    public async Task<Result<ProductResponse>> UpdateAsync(Guid id, ProductRequest request, CancellationToken ct)
    {
        var product = await _db.Set<Product>().FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return Error.NotFound("product_not_found", "Nie ma takiego produktu.");

        var articleId = request.ArticleId.Trim();

        // kategorię sprawdzamy tylko przy zmianie, żeby dało się edytować produkt, którego kategoria jest już nieaktywna
        if (request.CategoryId != product.CategoryId)
        {
            var categoryError = await CheckCategoryAsync(request.CategoryId, ct);
            if (categoryError is not null)
                return categoryError;
        }

        if (await ArticleIdExistsAsync(articleId, id, ct))
            return Error.Conflict("article_id_taken", "Produkt z takim numerem artykułu już istnieje.");

        Apply(product, request, articleId);

        await _db.SaveChangesAsync(ct);

        return ToResponse(product);
    }

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => SetActiveAsync(id, false, ct);

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => SetActiveAsync(id, true, ct);

    // Dezaktywacja zamiast usuwania: produkt zostaje w raportach, znika tylko z list wyboru.
    private async Task<Result> SetActiveAsync(Guid id, bool isActive, CancellationToken ct)
    {
        var product = await _db.Set<Product>().FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return Error.NotFound("product_not_found", "Nie ma takiego produktu.");

        // produkt nie może być aktywny w nieaktywnej kategorii
        if (isActive)
        {
            var categoryActive = await _db.Set<Category>()
                .AnyAsync(c => c.Id == product.CategoryId && c.IsActive, ct);

            if (!categoryActive)
                return Error.Conflict("category_inactive", "Nie można aktywować produktu z nieaktywnej kategorii.");
        }

        product.IsActive = isActive;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    // Kategoria musi istnieć i być aktywna. Zwraca Error albo null, gdy wszystko jest w porządku.
    private async Task<Error?> CheckCategoryAsync(Guid categoryId, CancellationToken ct)
    {
        var category = await _db.Set<Category>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId, ct);

        if (category is null)
            return Error.Validation("category_not_found", "Wybrana kategoria nie istnieje.");

        if (!category.IsActive)
            return Error.Validation("category_inactive", "Wybrana kategoria jest nieaktywna.");

        return null;
    }

    // Unikalność ArticleId obowiązuje także dla nieaktywnych (a baza także dla miękko usuniętych),
    // dlatego IgnoreQueryFilters. excludeId pomija edytowany produkt.
    private Task<bool> ArticleIdExistsAsync(string articleId, Guid? excludeId, CancellationToken ct)
        => _db.Set<Product>()
            .IgnoreQueryFilters()
            .AnyAsync(p => p.ArticleId == articleId && p.Id != excludeId, ct);

    private static void Apply(Product product, ProductRequest request, string articleId)
    {
        product.ArticleId = articleId;
        product.Name = request.Name.Trim();
        product.CategoryId = request.CategoryId;
        product.IsBio = request.IsBio;
        product.BarcodeCu = request.BarcodeCu;
        product.BarcodeTu = request.BarcodeTu;
        product.CusPerTu = request.CusPerTu;
        product.PiecesPerCu = request.PiecesPerCu;
        product.WeightPerCu = request.WeightPerCu;
        product.ConsumerAppUrl = request.ConsumerAppUrl;
    }

    private static ProductResponse ToResponse(Product p) => new(
        p.Id, p.ArticleId, p.Name, p.CategoryId, p.IsBio,
        p.BarcodeCu, p.BarcodeTu, p.CusPerTu, p.PiecesPerCu, p.WeightPerCu, p.ConsumerAppUrl,
        p.IsActive, p.CreatedAt, p.UpdatedAt, p.DeletedAt);
}
