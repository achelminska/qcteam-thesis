using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Products.DeactivateProduct;

[Route("api/products")]
public class DeactivateProductEndpoint : ApiControllerBase
{
    private readonly DeactivateProductHandler _handler;

    public DeactivateProductEndpoint(DeactivateProductHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
