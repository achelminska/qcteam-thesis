using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.RestoreInspection;

[Route("api/inspections")]
public class RestoreInspectionEndpoint : ApiControllerBase
{
    private readonly RestoreInspectionHandler _handler;

    public RestoreInspectionEndpoint(RestoreInspectionHandler handler) => _handler = handler;

    // Przywraca usuniętą inspekcję (Head albo jej twórca).
    [HttpPost("{id:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id)
        => ToActionResult(await _handler.HandleAsync(id, User.GetUserId(), User.IsHead()));
}
