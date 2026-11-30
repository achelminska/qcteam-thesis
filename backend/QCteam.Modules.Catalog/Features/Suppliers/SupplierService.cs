using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Suppliers;

public class SupplierService : ISupplierService
{
    private readonly IAppDbContext _db;

    public SupplierService(IAppDbContext db) => _db = db;

    public async Task<Result<SupplierResponse>> CreateAsync(SupplierRequest request, CancellationToken ct)
    {
        var supplier = new Supplier
        {
            Name = request.Name,
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address
        };

        _db.Set<Supplier>().Add(supplier);
        await _db.SaveChangesAsync(ct);

        return ToResponse(supplier);
    }

    public async Task<Result<SupplierResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var supplier = await _db.Set<Supplier>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (supplier is null)
            return Error.NotFound("supplier_not_found", "Nie ma takiego dostawcy.");

        return ToResponse(supplier);
    }

    public async Task<Result<List<SupplierResponse>>> ListAsync(string? search, bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<Supplier>().AsNoTracking();

        // domyślnie tylko aktywni; nieaktywni (dezaktywowani) są widoczni na życzenie
        if (!includeInactive)
            query = query.Where(s => s.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                (s.Name + " " + s.ContactPerson + " " + s.Email + " " + s.Phone + " " + s.Address)
                .ToLower().Contains(term));
        }

        var suppliers = await query.OrderBy(s => s.Name).ToListAsync(ct);

        return suppliers.Select(ToResponse).ToList();
    }

    public async Task<Result<SupplierResponse>> UpdateAsync(Guid id, SupplierRequest request, CancellationToken ct)
    {
        var supplier = await _db.Set<Supplier>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (supplier is null)
            return Error.NotFound("supplier_not_found", "Nie ma takiego dostawcy.");

        supplier.Name = request.Name;
        supplier.ContactPerson = request.ContactPerson;
        supplier.Email = request.Email;
        supplier.Phone = request.Phone;
        supplier.Address = request.Address;

        await _db.SaveChangesAsync(ct);

        return ToResponse(supplier);
    }

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => SetActiveAsync(id, false, ct);

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => SetActiveAsync(id, true, ct);

    // Dezaktywacja zamiast usuwania: rekord zostaje w bazie i w historii raportów, znika tylko z list wyboru.
    private async Task<Result> SetActiveAsync(Guid id, bool isActive, CancellationToken ct)
    {
        var supplier = await _db.Set<Supplier>().FirstOrDefaultAsync(s => s.Id == id, ct);

        if (supplier is null)
            return Error.NotFound("supplier_not_found", "Nie ma takiego dostawcy.");

        supplier.IsActive = isActive;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    private static SupplierResponse ToResponse(Supplier s) => new(
        s.Id, s.Name, s.ContactPerson, s.Email, s.Phone, s.Address,
        s.IsActive, s.CreatedAt, s.UpdatedAt, s.DeletedAt);
}