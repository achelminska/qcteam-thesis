using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.DeactivateSpecification;

[Route("api/specifications")]
public class DeactivateSpecificationEndpoint : ApiControllerBase
{
    private readonly DeactivateSpecificationHandler _handler;

    public DeactivateSpecificationEndpoint(DeactivateSpecificationHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
