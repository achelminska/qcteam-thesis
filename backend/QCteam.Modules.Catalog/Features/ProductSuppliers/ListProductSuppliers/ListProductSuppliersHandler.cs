using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers.ListProductSuppliers;

public class ListProductSuppliersHandler
{
    private readonly IProductSupplierService _service;

    public ListProductSuppliersHandler(IProductSupplierService service) => _service = service;

    public Task<Result<List<ProductSupplierResponse>>> HandleAsync(Guid productId, CancellationToken ct)
        => _service.ListAsync(productId, ct);
}
