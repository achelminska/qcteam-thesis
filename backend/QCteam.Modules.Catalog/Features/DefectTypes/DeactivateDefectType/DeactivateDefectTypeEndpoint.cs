using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DefectTypes.DeactivateDefectType;

[Route("api/defect-types")]
public class DeactivateDefectTypeEndpoint : ApiControllerBase
{
    private readonly DeactivateDefectTypeHandler _handler;

    public DeactivateDefectTypeEndpoint(DeactivateDefectTypeHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
