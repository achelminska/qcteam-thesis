using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DefectTypes.ActivateDefectType;

[Route("api/defect-types")]
public class ActivateDefectTypeEndpoint : ApiControllerBase
{
    private readonly ActivateDefectTypeHandler _handler;

    public ActivateDefectTypeEndpoint(ActivateDefectTypeHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
