using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers;

public class ProductSupplierService : IProductSupplierService
{
    private readonly IAppDbContext _db;

    public ProductSupplierService(IAppDbContext db) => _db = db;

    public async Task<Result<ProductSupplierResponse>> AddAsync(Guid productId, ProductSupplierRequest request)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId))
            return Error.NotFound("product_not_found", "Product not found.");

        var supplier = await _db.Set<Supplier>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SupplierId);

        if (supplier is null)
            return Error.Validation("supplier_not_found", "The selected supplier does not exist.");

        if (!supplier.IsActive)
            return Error.Validation("supplier_inactive", "The selected supplier is inactive.");

        // filtr w AppDbContext ukrywa usunięte powiązania, więc ponowne dodanie po usunięciu jest dozwolone
        if (await _db.Set<ProductSupplier>().AnyAsync(ps => ps.ProductId == productId && ps.SupplierId == request.SupplierId))
            return Error.Conflict("supplier_already_linked", "This supplier is already assigned to the product.");

        var link = new ProductSupplier
        {
            ProductId = productId,
            SupplierId = request.SupplierId
        };

        _db.Set<ProductSupplier>().Add(link);
        await _db.SaveChangesAsync();

        return new ProductSupplierResponse(
            link.Id, link.ProductId, link.SupplierId, supplier.Name, supplier.IsActive, link.CreatedAt);
    }

    public async Task<Result<List<ProductSupplierResponse>>> ListAsync(Guid productId, CancellationToken ct)
    {
        if (!await _db.Set<Product>().AnyAsync(p => p.Id == productId, ct))
            return Error.NotFound("product_not_found", "Product not found.");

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

    public async Task<Result> RemoveAsync(Guid productId, Guid supplierId)
    {
        var link = await _db.Set<ProductSupplier>()
            .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.SupplierId == supplierId);

        if (link is null)
            return Error.NotFound("product_supplier_not_found", "This supplier is not assigned to the product.");

        // miękkie usunięcie: rekord zostaje w bazie, filtr go ukrywa
        link.SoftDelete(DateTime.UtcNow);

        await _db.SaveChangesAsync();

        return Result.Success();
    }
}
