using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.SaveInspection;

[Route("api/inspections")]
public class SaveInspectionEndpoint : ApiControllerBase
{
    private readonly SaveInspectionHandler _handler;

    public SaveInspectionEndpoint(SaveInspectionHandler handler) => _handler = handler;

    // Zapisuje szkic: nagłówek, próbkę, odpowiedzi z pomiarami i uwagi (zastępują poprzednie).
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<InspectionResponse>> Save(Guid id, SaveInspectionRequest request)
        => ToActionResult(await _handler.HandleAsync(id, User.GetUserId(), User.IsHead(), request));
}
