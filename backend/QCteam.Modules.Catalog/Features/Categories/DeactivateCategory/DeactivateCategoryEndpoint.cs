using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Categories.DeactivateCategory;

[Route("api/categories")]
public class DeactivateCategoryEndpoint : ApiControllerBase
{
    private readonly DeactivateCategoryHandler _handler;

    public DeactivateCategoryEndpoint(DeactivateCategoryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
