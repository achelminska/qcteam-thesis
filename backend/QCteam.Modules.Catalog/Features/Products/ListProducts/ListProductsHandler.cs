using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Products.ListProducts;

public class ListProductsHandler
{
    private readonly IProductService _service;

    public ListProductsHandler(IProductService service) => _service = service;

    public Task<Result<List<ProductResponse>>> HandleAsync(string? search, bool includeInactive, CancellationToken ct)
        => _service.ListAsync(search, includeInactive, ct);
}
