using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Categories.ActivateCategory;

[Route("api/categories")]
public class ActivateCategoryEndpoint : ApiControllerBase
{
    private readonly ActivateCategoryHandler _handler;

    public ActivateCategoryEndpoint(ActivateCategoryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
