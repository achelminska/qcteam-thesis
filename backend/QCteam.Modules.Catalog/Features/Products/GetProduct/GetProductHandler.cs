using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products.GetProduct;

public class GetProductHandler
{
    private readonly IProductService _service;

    public GetProductHandler(IProductService service) => _service = service;

    public Task<Result<ProductResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
