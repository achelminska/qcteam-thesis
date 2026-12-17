using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers;

public interface IProductSupplierService
{
    Task<Result<ProductSupplierResponse>> AddAsync(Guid productId, ProductSupplierRequest request);
    Task<Result<List<ProductSupplierResponse>>> ListAsync(Guid productId, CancellationToken ct);
    Task<Result> RemoveAsync(Guid productId, Guid supplierId);
}
