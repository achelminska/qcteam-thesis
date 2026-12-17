using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers.RemoveProductSupplier;

public class RemoveProductSupplierHandler
{
    private readonly IProductSupplierService _service;

    public RemoveProductSupplierHandler(IProductSupplierService service) => _service = service;

    public Task<Result> HandleAsync(Guid productId, Guid supplierId)
        => _service.RemoveAsync(productId, supplierId);
}
