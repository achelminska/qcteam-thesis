using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers;

public class ProductSupplierService : IProductSupplierService
{
    private readonly IAppDbContext _db;

    public ProductSupplierService(IAppDbContext db) => _db = db;

    public async Task<Result<ProductSupplierResponse>> AddAsync(Guid productId, ProductSupplierRequest request, CancellationToken ct)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId, ct))
            return Error.NotFound("product_not_found", "Nie ma takiego produktu.");

        var supplier = await _db.Set<Supplier>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SupplierId, ct);

        if (supplier is null)
            return Error.Validation("supplier_not_found", "Wybrany dostawca nie istnieje.");

        if (!supplier.IsActive)
            return Error.Validation("supplier_inactive", "Wybrany dostawca jest nieaktywny.");

        // filtr w AppDbContext ukrywa usunięte powiązania, więc ponowne dodanie po usunięciu jest dozwolone
        if (await _db.Set<ProductSupplier>().AnyAsync(ps => ps.ProductId == productId && ps.SupplierId == request.SupplierId, ct))
            return Error.Conflict("supplier_already_linked", "Ten dostawca jest już przypisany do produktu.");

        var link = new ProductSupplier
        {
            ProductId = productId,
            SupplierId = request.SupplierId
        };

        _db.Set<ProductSupplier>().Add(link);
        await _db.SaveChangesAsync(ct);

        return new ProductSupplierResponse(
            link.Id, link.ProductId, link.SupplierId, supplier.Name, supplier.IsActive, link.CreatedAt);
    }

    public async Task<Result<List<ProductSupplierResponse>>> ListAsync(Guid productId, CancellationToken ct)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId, ct))
            return Error.NotFound("product_not_found", "Nie ma takiego produktu.");

        // nieaktywni dostawcy zostają na liście (historia), z flagą SupplierIsActive
        var links = await (
            from ps in _db.Set<ProductSupplier>().AsNoTracking()
            join s in _db.Set<Supplier>().AsNoTracking() on ps.SupplierId equals s.Id
            where ps.ProductId == productId
            orderby s.Name
            select new ProductSupplierResponse(ps.Id, ps.ProductId, ps.SupplierId, s.Name, s.IsActive, ps.CreatedAt)
        ).ToListAsync(ct);

        return links;
    }

    public async Task<Result> RemoveAsync(Guid productId, Guid supplierId, CancellationToken ct)
    {
        var link = await _db.Set<ProductSupplier>()
            .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.SupplierId == supplierId, ct);

        if (link is null)
            return Error.NotFound("product_supplier_not_found", "Ten dostawca nie jest przypisany do produktu.");

        // miękkie usunięcie: rekord zostaje w bazie, filtr go ukrywa
        link.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
