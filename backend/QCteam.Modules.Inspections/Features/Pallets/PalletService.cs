using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Inspections.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Pallets;

public class PalletService : IPalletService
{
    private readonly IAppDbContext _db;

    public PalletService(IAppDbContext db) => _db = db;

    public async Task<Result<List<PalletDuplicate>>> FindDuplicatesAsync(IReadOnlyCollection<string> numbers, Guid? exceptInspectionId, CancellationToken ct)
    {
        if (numbers.Count == 0)
            return new List<PalletDuplicate>();

        // filtr zapytań ukrywa usunięte inspekcje, więc ich palety nie wywołują ostrzeżenia (v2.7)
        return await (
            from pallet in _db.Set<InspectionPallet>().AsNoTracking()
            join i in _db.Set<Inspection>().AsNoTracking() on pallet.InspectionId equals i.Id
            join t in _db.Set<InspectionType>().AsNoTracking() on i.InspectionTypeId equals t.Id
            join p in _db.Set<Product>().AsNoTracking() on i.ProductId equals p.Id
            where numbers.Contains(pallet.PalletNumber) && (exceptInspectionId == null || i.Id != exceptInspectionId)
            orderby i.StartedAt descending
            select new PalletDuplicate(pallet.PalletNumber, i.Id, p.Name, t.Name, i.Status, i.StartedAt))
            .ToListAsync(ct);
    }
}
