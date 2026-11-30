using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products.ActivateProduct;

public class ActivateProductHandler
{
    private readonly IProductService _service;

    public ActivateProductHandler(IProductService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.ActivateAsync(id, ct);
}
