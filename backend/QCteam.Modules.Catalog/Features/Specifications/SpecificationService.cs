using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications;

public class SpecificationService : ISpecificationService
{
    private readonly IAppDbContext _db;

    public SpecificationService(IAppDbContext db) => _db = db;

    public async Task<Result<SpecificationResponse>> CreateAsync(SpecificationRequest request)
    {
        var error = await CheckOwnerAsync(request, null)
                    ?? await CheckNameAsync(request, null);
        if (error is not null)
            return error;

        var specification = new Specification();
        Apply(specification, request);

        _db.Set<Specification>().Add(specification);
        await _db.SaveChangesAsync();

        return ToResponse(specification);
    }

    public async Task<Result<SpecificationResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Specification not found.");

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

    public async Task<Result<SpecificationResponse>> UpdateAsync(Guid id, SpecificationRequest request)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Specification not found.");

        var error = await CheckOwnerAsync(request, specification)
                    ?? await CheckNameAsync(request, specification);
        if (error is not null)
            return error;

        Apply(specification, request);

        await _db.SaveChangesAsync();

        return ToResponse(specification);
    }

    public async Task<Result> DeactivateAsync(Guid id)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Specification not found.");

        specification.IsActive = false;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result> ActivateAsync(Guid id)
    {
        var specification = await _db.Set<Specification>().FirstOrDefaultAsync(s => s.Id == id);

        if (specification is null)
            return Error.NotFound("specification_not_found", "Specification not found.");

        // norma nie może być aktywna u nieaktywnego właściciela (produktu albo kategorii)
        var ownerActive = specification.ProductId is not null
            ? await _db.Set<Product>().AnyAsync(p => p.Id == specification.ProductId && p.IsActive)
            : await _db.Set<Category>().AnyAsync(c => c.Id == specification.CategoryId && c.IsActive);

        if (!ownerActive)
            return Error.Conflict("owner_inactive", "Cannot activate a specification of an inactive product or category.");

        // dwie aktywne normy o tej samej nazwie u jednego właściciela byłyby niejednoznaczne
        var nameTaken = await NameTakenAsync(specification.ProductId, specification.CategoryId, specification.Name, specification.Id);

        if (nameTaken)
            return Error.Conflict("specification_name_taken", "An active specification with this name already exists.");

        specification.IsActive = true;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    // Właściciel (produkt albo kategoria) musi istnieć i być aktywny.
    // Przy edycji sprawdzamy go tylko, gdy się zmienił.
    private async Task<Error?> CheckOwnerAsync(SpecificationRequest request, Specification? existing)
    {
        if (request.ProductId is not null && request.ProductId != existing?.ProductId)
        {
            var product = await _db.Set<Product>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProductId);

            if (product is null)
                return Error.Validation("product_not_found", "The selected product does not exist.");

            if (!product.IsActive)
                return Error.Validation("product_inactive", "The selected product is inactive.");
        }

        if (request.CategoryId is not null && request.CategoryId != existing?.CategoryId)
        {
            var category = await _db.Set<Category>().AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.CategoryId);

            if (category is null)
                return Error.Validation("category_not_found", "The selected category does not exist.");

            if (!category.IsActive)
                return Error.Validation("category_inactive", "The selected category is inactive.");
        }

        return null;
    }

    // Nazwa normy jest unikalna u jednego właściciela wśród aktywnych (formularz odwołuje się do normy po nazwie).
    private async Task<Error?> CheckNameAsync(SpecificationRequest request, Specification? existing)
    {
        var taken = await NameTakenAsync(request.ProductId, request.CategoryId, request.Name.Trim(), existing?.Id);

        return taken
            ? Error.Conflict("specification_name_taken", "An active specification with this name already exists.")
            : null;
    }

    private Task<bool> NameTakenAsync(Guid? productId, Guid? categoryId, string name, Guid? excludeId)
        => _db.Set<Specification>().AnyAsync(s =>
            s.IsActive
            && s.ProductId == productId
            && s.CategoryId == categoryId
            && s.Name == name
            && s.Id != excludeId);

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
