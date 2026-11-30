using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Products.ActivateProduct;

[Route("api/products")]
public class ActivateProductEndpoint : ApiControllerBase
{
    private readonly ActivateProductHandler _handler;

    public ActivateProductEndpoint(ActivateProductHandler handler) => _handler = handler;

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
