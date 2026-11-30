using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products.DeactivateProduct;

public class DeactivateProductHandler
{
    private readonly IProductService _service;

    public DeactivateProductHandler(IProductService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeactivateAsync(id, ct);
}
