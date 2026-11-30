using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products.UpdateProduct;

public class UpdateProductHandler
{
    private readonly IProductService _service;

    public UpdateProductHandler(IProductService service) => _service = service;

    public async Task<Result<ProductResponse>> HandleAsync(Guid id, ProductRequest request, CancellationToken ct)
    {
        var error = ProductRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.UpdateAsync(id, request, ct);
    }
}
