using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications;

public class SpecificationService : ISpecificationService
{
    private readonly IAppDbContext _db;

    public SpecificationService(IAppDbContext db) => _db = db;

    public async Task<Result<SpecificationResponse>> CreateAsync(SpecificationRequest request, CancellationToken ct)
    {
        var error = await CheckOwnerAsync(request, null, ct)
                    ?? await CheckNameAsync(request, null, ct);
        if (error is not null)
            return error;

        var specification = new Specification();
        Apply(specification, request);

        _db.Set<Specification>().Add(specification);
        await _db.SaveChangesAsync(ct);

        return ToResponse(specification);
    }

    public async Task<Result<SpecificationResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Nie ma takiej normy.");

        return ToResponse(specification);
    }

    public async Task<Result<List<SpecificationResponse>>> ListAsync(Guid? productId, Guid? categoryId, bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<Specification>().AsNoTracking();

        // domyślnie tylko aktywne; nieaktywne (dezaktywowane) są widoczne na życzenie
        if (!includeInactive)
            query = query.Where(s => s.IsActive);

        if (productId is not null)
            query = query.Where(s => s.ProductId == productId);

        if (categoryId is not null)
            query = query.Where(s => s.CategoryId == categoryId);

        var specifications = await query.OrderBy(s => s.Name).ToListAsync(ct);

        return specifications.Select(ToResponse).ToList();
    }

    public async Task<Result<SpecificationResponse>> UpdateAsync(Guid id, SpecificationRequest request, CancellationToken ct)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Nie ma takiej normy.");

        var error = await CheckOwnerAsync(request, specification, ct)
                    ?? await CheckNameAsync(request, specification, ct);
        if (error is not null)
            return error;

        Apply(specification, request);

        await _db.SaveChangesAsync(ct);

        return ToResponse(specification);
    }

    public async Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Nie ma takiej normy.");

        specification.IsActive = false;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task<Result> ActivateAsync(Guid id, CancellationToken ct)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Nie ma takiej normy.");

        // norma nie może być aktywna u nieaktywnego właściciela (produktu albo kategorii)
        var ownerActive = specification.ProductId is not null
            ? await _db.Set<Product>().AnyAsync(p => p.Id == specification.ProductId && p.IsActive, ct)
            : await _db.Set<Category>().AnyAsync(c => c.Id == specification.CategoryId && c.IsActive, ct);

        if (!ownerActive)
            return Error.Conflict("owner_inactive", "Nie można aktywować normy nieaktywnego produktu lub kategorii.");

        // dwie aktywne normy o tej samej nazwie u jednego właściciela byłyby niejednoznaczne
        var nameTaken = await NameTakenAsync(specification.ProductId, specification.CategoryId, specification.Name, specification.Id, ct);

        if (nameTaken)
            return Error.Conflict("specification_name_taken", "Aktywna norma o tej nazwie już istnieje.");

        specification.IsActive = true;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    // Właściciel (produkt albo kategoria) musi istnieć i być aktywny.
    // Przy edycji sprawdzamy go tylko, gdy się zmienił.
    private async Task<Error?> CheckOwnerAsync(SpecificationRequest request, Specification? existing, CancellationToken ct)
    {
        if (request.ProductId is not null && request.ProductId != existing?.ProductId)
        {
            var product = await _db.Set<Product>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProductId, ct);

            if (product is null)
                return Error.Validation("product_not_found", "Wybrany produkt nie istnieje.");

            if (!product.IsActive)
                return Error.Validation("product_inactive", "Wybrany produkt jest nieaktywny.");
        }

        if (request.CategoryId is not null && request.CategoryId != existing?.CategoryId)
        {
            var category = await _db.Set<Category>().AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.CategoryId, ct);

            if (category is null)
                return Error.Validation("category_not_found", "Wybrana kategoria nie istnieje.");

            if (!category.IsActive)
                return Error.Validation("category_inactive", "Wybrana kategoria jest nieaktywna.");
        }

        return null;
    }

    // Nazwa normy jest unikalna u jednego właściciela wśród aktywnych (formularz odwołuje się do normy po nazwie).
    private async Task<Error?> CheckNameAsync(SpecificationRequest request, Specification? existing, CancellationToken ct)
    {
        var taken = await NameTakenAsync(request.ProductId, request.CategoryId, request.Name.Trim(), existing?.Id, ct);

        return taken
            ? Error.Conflict("specification_name_taken", "Aktywna norma o tej nazwie już istnieje.")
            : null;
    }

    private Task<bool> NameTakenAsync(Guid? productId, Guid? categoryId, string name, Guid? excludeId, CancellationToken ct)
        => _db.Set<Specification>().AnyAsync(s =>
            s.IsActive
            && s.ProductId == productId
            && s.CategoryId == categoryId
            && s.Name == name
            && s.Id != excludeId, ct);

    private static void Apply(Specification specification, SpecificationRequest request)
    {
        specification.ProductId = request.ProductId;
        specification.CategoryId = request.CategoryId;
        specification.Name = request.Name.Trim();
        specification.Unit = request.Unit.Trim();
        specification.Basis = request.Basis;
        specification.Min = request.Min;
        specification.Max = request.Max;
    }

    private static SpecificationResponse ToResponse(Specification s) => new(
        s.Id, s.ProductId, s.CategoryId, s.Name, s.Unit, s.Basis, s.Min, s.Max,
        s.IsActive, s.CreatedAt, s.UpdatedAt, s.DeletedAt);
}
