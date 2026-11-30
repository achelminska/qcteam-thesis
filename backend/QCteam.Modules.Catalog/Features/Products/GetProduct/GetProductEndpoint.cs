using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Products.GetProduct;

[Route("api/products")]
public class GetProductEndpoint : ApiControllerBase
{
    private readonly GetProductHandler _handler;

    public GetProductEndpoint(GetProductHandler handler) => _handler = handler;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
