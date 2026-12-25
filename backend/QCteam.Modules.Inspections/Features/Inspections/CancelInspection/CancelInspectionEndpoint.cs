using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.CancelInspection;

[Route("api/inspections")]
public class CancelInspectionEndpoint : ApiControllerBase
{
    private readonly CancelInspectionHandler _handler;

    public CancelInspectionEndpoint(CancelInspectionHandler handler) => _handler = handler;

    // Anuluje szkic.
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id)
        => ToActionResult(await _handler.HandleAsync(id, User.GetUserId(), User.IsHead()));
}
