using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers.AddProductSupplier;

public class AddProductSupplierHandler
{
    private readonly IProductSupplierService _service;

    public AddProductSupplierHandler(IProductSupplierService service) => _service = service;

    public async Task<Result<ProductSupplierResponse>> HandleAsync(Guid productId, ProductSupplierRequest request, CancellationToken ct)
    {
        if (request.SupplierId == Guid.Empty)
            return Error.Validation("supplier_required", "Dostawca jest wymagany.");

        return await _service.AddAsync(productId, request, ct);
    }
}
