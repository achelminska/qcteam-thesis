using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products.CreateProduct;

public class CreateProductHandler
{
    private readonly IProductService _service;

    public CreateProductHandler(IProductService service) => _service = service;

    public async Task<Result<ProductResponse>> HandleAsync(ProductRequest request, CancellationToken ct)
    {
        var error = ProductRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(request, ct);
    }
}
