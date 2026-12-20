using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products;

public class ProductService : IProductService
{
    private readonly IAppDbContext _db;

    public ProductService(IAppDbContext db) => _db = db;

    public async Task<Result<ProductResponse>> CreateAsync(ProductRequest request)
    {
        var articleId = request.ArticleId.Trim();

        var categoryError = await CheckCategoryAsync(request.CategoryId);
        if (categoryError is not null)
            return categoryError;

        if (await ArticleIdExistsAsync(articleId, null))
            return Error.Conflict("article_id_taken", "A product with this article ID already exists.");

        if (await BarcodeExistsAsync(request, null))
            return Error.Conflict("barcode_taken", "A product with this barcode already exists.");

        var product = new Product();
        Apply(product, request, articleId);

        _db.Set<Product>().Add(product);
        await _db.SaveChangesAsync();

        return ToResponse(product);
    }

    public async Task<Result<ProductResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var product = await _db.Set<Product>().FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null)
            return Error.NotFound("product_not_found", "Product not found.");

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

    public async Task<Result<ProductResponse>> UpdateAsync(Guid id, ProductRequest request)
    {
        var product = await _db.Set<Product>().FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return Error.NotFound("product_not_found", "Product not found.");

        var articleId = request.ArticleId.Trim();

        // kategorię sprawdzamy tylko przy zmianie, żeby dało się edytować produkt, którego kategoria jest już nieaktywna
        if (request.CategoryId != product.CategoryId)
        {
            var categoryError = await CheckCategoryAsync(request.CategoryId);
            if (categoryError is not null)
                return categoryError;
        }

        if (await ArticleIdExistsAsync(articleId, id))
            return Error.Conflict("article_id_taken", "A product with this article ID already exists.");

        if (await BarcodeExistsAsync(request, id))
            return Error.Conflict("barcode_taken", "A product with this barcode already exists.");

        Apply(product, request, articleId);

        await _db.SaveChangesAsync();

        return ToResponse(product);
    }

    public Task<Result> DeactivateAsync(Guid id)
        => SetActiveAsync(id, false);

    public Task<Result> ActivateAsync(Guid id)
        => SetActiveAsync(id, true);

    // Dezaktywacja zamiast usuwania: produkt zostaje w raportach, znika tylko z list wyboru.
    private async Task<Result> SetActiveAsync(Guid id, bool isActive)
    {
        var product = await _db.Set<Product>().FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return Error.NotFound("product_not_found", "Product not found.");

        // produkt nie może być aktywny w nieaktywnej kategorii
        if (isActive)
        {
            var categoryActive = await _db.Set<Category>()
                .AnyAsync(c => c.Id == product.CategoryId && c.IsActive);

            if (!categoryActive)
                return Error.Conflict("category_inactive", "Cannot activate a product from an inactive category.");
        }

        product.IsActive = isActive;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Kategoria musi istnieć i być aktywna. Zwraca Error albo null, gdy wszystko jest w porządku.
    private async Task<Error?> CheckCategoryAsync(Guid categoryId)
    {
        var category = await _db.Set<Category>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category is null)
            return Error.Validation("category_not_found", "The selected category does not exist.");

        if (!category.IsActive)
            return Error.Validation("category_inactive", "The selected category is inactive.");

        return null;
    }

    // Unikalność ArticleId obowiązuje także dla nieaktywnych (a baza także dla miękko usuniętych),
    // dlatego IgnoreQueryFilters. excludeId pomija edytowany produkt.
    private Task<bool> ArticleIdExistsAsync(string articleId, Guid? excludeId)
        => _db.Set<Product>()
            .IgnoreQueryFilters()
            .AnyAsync(p => p.ArticleId == articleId && p.Id != excludeId);

    // Skaner dopasowuje produkt po dowolnym z kodów, więc kod musi wskazywać jeden produkt: sprawdzamy oba pola
    // (CU i TU) u wszystkich innych produktów, także nieaktywnych i miękko usuniętych (tak samo jak przy ArticleId).
    private Task<bool> BarcodeExistsAsync(ProductRequest request, Guid? excludeId)
    {
        var codes = new[] { NormalizeBarcode(request.BarcodeCu), NormalizeBarcode(request.BarcodeTu) }
            .OfType<string>()
            .Distinct()
            .ToList();

        if (codes.Count == 0)
            return Task.FromResult(false);

        return _db.Set<Product>()
            .IgnoreQueryFilters()
            .AnyAsync(p => p.Id != excludeId
                && ((p.BarcodeCu != null && codes.Contains(p.BarcodeCu))
                    || (p.BarcodeTu != null && codes.Contains(p.BarcodeTu))));
    }

    // Pusty kod to brak kodu (null), inaczej indeks unikalny traktowałby "" jak zwykłą wartość.
    private static string? NormalizeBarcode(string? barcode)
        => string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim();

    private static void Apply(Product product, ProductRequest request, string articleId)
    {
        product.ArticleId = articleId;
        product.Name = request.Name.Trim();
        product.CategoryId = request.CategoryId;
        product.IsBio = request.IsBio;
        product.BarcodeCu = NormalizeBarcode(request.BarcodeCu);
        product.BarcodeTu = NormalizeBarcode(request.BarcodeTu);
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
