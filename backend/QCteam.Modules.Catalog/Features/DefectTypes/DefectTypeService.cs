using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes;

public class DefectTypeService : IDefectTypeService
{
    private readonly IAppDbContext _db;

    public DefectTypeService(IAppDbContext db) => _db = db;

    public async Task<Result<DefectTypeResponse>> CreateAsync(DefectTypeRequest request, CancellationToken ct)
    {
        var error = await CheckReferencesAsync(request, null, ct);
        if (error is not null)
            return error;

        var defectType = new DefectType();
        Apply(defectType, request);

        _db.Set<DefectType>().Add(defectType);
        await _db.SaveChangesAsync(ct);

        return ToResponse(defectType);
    }

    public async Task<Result<DefectTypeResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var defectType = await _db.Set<DefectType>().FirstOrDefaultAsync(d => d.Id == id, ct);

        if (defectType is null)
            return Error.NotFound("defect_type_not_found", "Nie ma takiego rodzaju usterki.");

        return ToResponse(defectType);
    }

    public async Task<Result<List<DefectTypeResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<DefectType>().AsNoTracking();

        // domyślnie tylko aktywne; nieaktywne (dezaktywowane) są widoczne na życzenie
        if (!includeInactive)
            query = query.Where(d => d.IsActive);

        var defectTypes = await query.OrderBy(d => d.Name).ToListAsync(ct);

        return defectTypes.Select(ToResponse).ToList();
    }

    public async Task<Result<DefectTypeResponse>> UpdateAsync(Guid id, DefectTypeRequest request, CancellationToken ct)
    {
        var defectType = await _db.Set<DefectType>().FirstOrDefaultAsync(d => d.Id == id, ct);

        if (defectType is null)
            return Error.NotFound("defect_type_not_found", "Nie ma takiego rodzaju usterki.");

        var error = await CheckReferencesAsync(request, defectType, ct);
        if (error is not null)
            return error;

        Apply(defectType, request);

        await _db.SaveChangesAsync(ct);

        return ToResponse(defectType);
    }

    public async Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
    {
        var defectType = await _db.Set<DefectType>().FirstOrDefaultAsync(d => d.Id == id, ct);

        if (defectType is null)
            return Error.NotFound("defect_type_not_found", "Nie ma takiego rodzaju usterki.");

        // aktywna podkategoria usterki zostałaby bez aktywnego rodzica
        if (await _db.Set<DefectType>().AnyAsync(d => d.ParentId == id && d.IsActive, ct))
            return Error.Conflict("defect_type_has_children", "Nie można dezaktywować usterki, która ma aktywne podusterki.");

        defectType.IsActive = false;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> ActivateAsync(Guid id, CancellationToken ct)
    {
        var defectType = await _db.Set<DefectType>().FirstOrDefaultAsync(d => d.Id == id, ct);

        if (defectType is null)
            return Error.NotFound("defect_type_not_found", "Nie ma takiego rodzaju usterki.");

        // usterka nie może być aktywna, gdy jej rodzic jest nieaktywny
        if (defectType.ParentId is not null)
        {
            var parentActive = await _db.Set<DefectType>()
                .AnyAsync(d => d.Id == defectType.ParentId && d.IsActive, ct);

            if (!parentActive)
                return Error.Conflict("parent_inactive", "Nie można aktywować usterki, której nadrzędna usterka jest nieaktywna.");
        }

        defectType.IsActive = true;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    // Sprawdza rodzica, kategorię i produkt. Przy edycji tylko to, co się zmieniło,
    // żeby dało się poprawić nazwę usterki, której kategoria została później dezaktywowana.
    private async Task<Error?> CheckReferencesAsync(DefectTypeRequest request, DefectType? existing, CancellationToken ct)
    {
        if (request.ParentId is not null && request.ParentId != existing?.ParentId)
        {
            if (request.ParentId == existing?.Id)
                return Error.Validation("defect_type_parent_self", "Usterka nie może być swoim własnym rodzicem.");

            var parent = await _db.Set<DefectType>()
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == request.ParentId, ct);

            if (parent is null)
                return Error.Validation("parent_not_found", "Wybrana nadrzędna usterka nie istnieje.");

            if (!parent.IsActive)
                return Error.Validation("parent_inactive", "Wybrana nadrzędna usterka jest nieaktywna.");

            // drzewo nie może mieć pętli: nowy rodzic nie może być potomkiem edytowanej usterki
            if (existing is not null && await IsDescendantAsync(parent, existing.Id, ct))
                return Error.Validation("defect_type_cycle", "Rodzic nie może być potomkiem tej usterki.");
        }

        if (request.CategoryId is not null && request.CategoryId != existing?.CategoryId)
        {
            var category = await _db.Set<Category>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.CategoryId, ct);

            if (category is null)
                return Error.Validation("category_not_found", "Wybrana kategoria nie istnieje.");

            if (!category.IsActive)
                return Error.Validation("category_inactive", "Wybrana kategoria jest nieaktywna.");
        }

        if (request.ProductId is not null && request.ProductId != existing?.ProductId)
        {
            var product = await _db.Set<Product>()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.ProductId, ct);

            if (product is null)
                return Error.Validation("product_not_found", "Wybrany produkt nie istnieje.");

            if (!product.IsActive)
                return Error.Validation("product_inactive", "Wybrany produkt jest nieaktywny.");
        }

        return null;
    }

    // Idzie od kandydata na rodzica w górę drzewa; zwraca true, jeśli po drodze napotka ancestorId
    // (czyli kandydat jest potomkiem edytowanej usterki, a przypisanie go na rodzica zrobiłoby pętlę).
    private async Task<bool> IsDescendantAsync(DefectType candidate, Guid ancestorId, CancellationToken ct)
    {
        var parentId = candidate.ParentId;

        while (parentId is not null)
        {
            if (parentId == ancestorId)
                return true;

            var currentId = parentId.Value;
            parentId = await _db.Set<DefectType>()
                .AsNoTracking()
                .Where(d => d.Id == currentId)
                .Select(d => d.ParentId)
                .FirstOrDefaultAsync(ct);
        }

        return false;
    }

    private static void Apply(DefectType defectType, DefectTypeRequest request)
    {
        defectType.ParentId = request.ParentId;
        defectType.Name = request.Name.Trim();
        defectType.Tolerance = request.Tolerance;
        defectType.CategoryId = request.CategoryId;
        defectType.ProductId = request.ProductId;
    }

    private static DefectTypeResponse ToResponse(DefectType d) => new(
        d.Id, d.ParentId, d.Name, d.Tolerance, d.CategoryId, d.ProductId,
        d.IsActive, d.CreatedAt, d.UpdatedAt, d.DeletedAt);
}
