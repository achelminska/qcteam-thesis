using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories;

public class CategoryService : ICategoryService
{
    private readonly IAppDbContext _db;

    public CategoryService(IAppDbContext db) => _db = db;

    public async Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request, CancellationToken ct)
    {
        var parentError = await CheckParentAsync(request.ParentId, ct);
        if (parentError is not null)
            return parentError;

        var category = new Category
        {
            Name = request.Name,
            ParentId = request.ParentId,
            SortOrder = request.SortOrder
        };

        _db.Set<Category>().Add(category);
        await _db.SaveChangesAsync(ct);

        return ToResponse(category);
    }

    public async Task<Result<CategoryResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var category = await _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
            return Error.NotFound("category_not_found", "Nie ma takiej kategorii.");

        return ToResponse(category);
    }

    public async Task<Result<List<CategoryResponse>>> ListAsync(CancellationToken ct)
    {
        var categories = await _db.Set<Category>()
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(ct);

        return categories.Select(ToResponse).ToList();
    }

    public async Task<Result<CategoryResponse>> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct)
    {
        var category = await _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
            return Error.NotFound("category_not_found", "Nie ma takiej kategorii.");

        // kategoria nie może być swoim własnym rodzicem
        if (request.ParentId == id)
            return Error.Validation("category_parent_self", "Kategoria nie może być swoim własnym rodzicem.");

        // kategoria, która ma już podkategorie, nie może sama dostać rodzica (wyszłyby trzy poziomy)
        if (request.ParentId is not null && await _db.Set<Category>().AnyAsync(c => c.ParentId == id, ct))
            return Error.Validation("category_depth_exceeded", "Kategoria z podkategoriami nie może zostać podkategorią.");

        var parentError = await CheckParentAsync(request.ParentId, ct);
        if (parentError is not null)
            return parentError;

        category.Name = request.Name;
        category.ParentId = request.ParentId;
        category.SortOrder = request.SortOrder;

        await _db.SaveChangesAsync(ct);

        return ToResponse(category);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken ct)
    {
        var category = await _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
            return Error.NotFound("category_not_found", "Nie ma takiej kategorii.");

        // usunięte (soft delete) podkategorie nie liczą się, bo filtr w AppDbContext ich nie zwraca
        if (await _db.Set<Category>().AnyAsync(c => c.ParentId == id, ct))
            return Error.Conflict("category_has_children", "Nie można usunąć kategorii, która ma podkategorie.");

        category.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    // Sprawdza, czy wskazany rodzic istnieje i czy jest kategorią główną (inaczej byłyby trzy poziomy).
    // Zwraca Error albo null, gdy wszystko jest w porządku.
    private async Task<Error?> CheckParentAsync(Guid? parentId, CancellationToken ct)
    {
        if (parentId is null)
            return null;

        var parent = await _db.Set<Category>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == parentId.Value, ct);

        if (parent is null)
            return Error.Validation("parent_not_found", "Wybrana kategoria nadrzędna nie istnieje.");

        if (parent.ParentId is not null)
            return Error.Validation("category_depth_exceeded", "Kategorie mogą mieć maksymalnie dwa poziomy.");

        return null;
    }

    private static CategoryResponse ToResponse(Category c) => new(
        c.Id, c.Name, c.ParentId, c.SortOrder,
        c.IsActive, c.CreatedAt, c.UpdatedAt, c.DeletedAt);
}
