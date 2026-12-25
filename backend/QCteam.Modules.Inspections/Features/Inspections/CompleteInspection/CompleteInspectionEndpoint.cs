using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.CompleteInspection;

[Route("api/inspections")]
public class CompleteInspectionEndpoint : ApiControllerBase
{
    private readonly CompleteInspectionHandler _handler;

    public CompleteInspectionEndpoint(CompleteInspectionHandler handler) => _handler = handler;

    // Kończy szkic: ustawia wynik i zapisuje listę pustych pól wymaganych.
    [HttpPost("{id:guid}/complete")]
    public async Task<ActionResult<InspectionResponse>> Complete(Guid id, CompleteInspectionRequest request)
        => ToActionResult(await _handler.HandleAsync(id, User.GetUserId(), User.IsHead(), request));
}
