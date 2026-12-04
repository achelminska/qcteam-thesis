using QCteam.Modules.Catalog.Features.ProductSuppliers;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeProductSupplierService : IProductSupplierService
{
    public bool AddCalled { get; private set; }

    public Task<Result<ProductSupplierResponse>> AddAsync(Guid productId, ProductSupplierRequest request, CancellationToken ct)
    {
        AddCalled = true;
        return Task.FromResult<Result<ProductSupplierResponse>>(new ProductSupplierResponse(
            Guid.NewGuid(), productId, request.SupplierId, "Dostawca", true, DateTime.UtcNow));
    }

    public Task<Result<List<ProductSupplierResponse>>> ListAsync(Guid productId, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> RemoveAsync(Guid productId, Guid supplierId, CancellationToken ct)
        => throw new NotImplementedException();
}
