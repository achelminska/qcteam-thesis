using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Products.ListProducts;

[Route("api/products")]
public class ListProductsEndpoint : ApiControllerBase
{
    private readonly ListProductsHandler _handler;

    public ListProductsEndpoint(ListProductsHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> List(string? search, bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(search, includeInactive, ct));
}
