using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Categories;

public class CategoryService : ICategoryService
{
    private readonly IAppDbContext _db;

    public CategoryService(IAppDbContext db) => _db = db;

    public async Task<Result<CategoryResponse>> CreateAsync(CategoryRequest request)
    {
        var parentError = await CheckParentAsync(request.ParentId);
        if (parentError is not null)
            return parentError;

        var category = new Category
        {
            Name = request.Name,
            ParentId = request.ParentId,
            SortOrder = request.SortOrder
        };

        _db.Set<Category>().Add(category);
        await _db.SaveChangesAsync();

        return ToResponse(category);
    }

    public async Task<Result<CategoryResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var category = await _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id, ct);

        if (category is null)
            return Error.NotFound("category_not_found", "Category not found.");

        return ToResponse(category);
    }

    public async Task<Result<List<CategoryResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<Category>().AsNoTracking();

        // domyślnie tylko aktywne; nieaktywne (dezaktywowane) są widoczne na życzenie
        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        var categories = await query
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(ct);

        return categories.Select(ToResponse).ToList();
    }

    public async Task<Result<CategoryResponse>> UpdateAsync(Guid id, CategoryRequest request)
    {
        var category = await _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return Error.NotFound("category_not_found", "Category not found.");

        // kategoria nie może być swoim własnym rodzicem
        if (request.ParentId == id)
            return Error.Validation("category_parent_self", "A category cannot be its own parent.");

        // kategoria, która ma już podkategorie, nie może sama dostać rodzica (wyszłyby trzy poziomy)
        if (request.ParentId is not null && await _db.Set<Category>().AnyAsync(c => c.ParentId == id))
            return Error.Validation("category_depth_exceeded", "A category with subcategories cannot become a subcategory.");

        var parentError = await CheckParentAsync(request.ParentId);
        if (parentError is not null)
            return parentError;

        category.Name = request.Name;
        category.ParentId = request.ParentId;
        category.SortOrder = request.SortOrder;

        await _db.SaveChangesAsync();

        return ToResponse(category);
    }

    public async Task<Result> DeactivateAsync(Guid id)
    {
        var category = await _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return Error.NotFound("category_not_found", "Category not found.");

        // nieaktywne podkategorie nie blokują, ale aktywna podkategoria zostałaby bez aktywnego rodzica
        if (await _db.Set<Category>().AnyAsync(c => c.ParentId == id && c.IsActive))
            return Error.Conflict("category_has_children", "Cannot deactivate a category that has active subcategories.");

        // produkt nie może zostać aktywny w nieaktywnej kategorii
        if (await _db.Set<Product>().AnyAsync(p => p.CategoryId == id && p.IsActive))
            return Error.Conflict("category_has_products", "Cannot deactivate a category that has active products.");

        category.IsActive = false;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> ActivateAsync(Guid id)
    {
        var category = await _db.Set<Category>().FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return Error.NotFound("category_not_found", "Category not found.");

        // podkategoria nie może być aktywna, gdy jej rodzic jest nieaktywny
        if (category.ParentId is not null)
        {
            var parentActive = await _db.Set<Category>()
                .AnyAsync(c => c.Id == category.ParentId && c.IsActive);

            if (!parentActive)
                return Error.Conflict("parent_inactive", "Cannot activate a subcategory whose parent category is inactive.");
        }

        category.IsActive = true;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Sprawdza, czy wskazany rodzic istnieje i czy jest kategorią główną (inaczej byłyby trzy poziomy).
    // Zwraca Error albo null, gdy wszystko jest w porządku.
    private async Task<Error?> CheckParentAsync(Guid? parentId)
    {
        if (parentId is null)
            return null;

        var parent = await _db.Set<Category>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == parentId.Value);

        if (parent is null)
            return Error.Validation("parent_not_found", "The selected parent category does not exist.");

        if (!parent.IsActive)
            return Error.Validation("parent_inactive", "The selected parent category is inactive.");

        if (parent.ParentId is not null)
            return Error.Validation("category_depth_exceeded", "Categories can have at most two levels.");

        return null;
    }

    private static CategoryResponse ToResponse(Category c) => new(
        c.Id, c.Name, c.ParentId, c.SortOrder,
        c.IsActive, c.CreatedAt, c.UpdatedAt, c.DeletedAt);
}
