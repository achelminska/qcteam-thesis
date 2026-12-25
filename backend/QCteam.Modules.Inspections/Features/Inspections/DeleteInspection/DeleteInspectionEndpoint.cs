using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.DeleteInspection;

[Route("api/inspections")]
public class DeleteInspectionEndpoint : ApiControllerBase
{
    private readonly DeleteInspectionHandler _handler;

    public DeleteInspectionEndpoint(DeleteInspectionHandler handler) => _handler = handler;

    // Usuwa inspekcję miękko (Head albo jej twórca).
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => ToActionResult(await _handler.HandleAsync(id, User.GetUserId(), User.IsHead()));
}
