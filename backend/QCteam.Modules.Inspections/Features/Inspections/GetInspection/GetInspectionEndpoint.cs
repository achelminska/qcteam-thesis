using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.GetInspection;

[Route("api/inspections")]
public class GetInspectionEndpoint : ApiControllerBase
{
    private readonly GetInspectionHandler _handler;

    public GetInspectionEndpoint(GetInspectionHandler handler) => _handler = handler;

    // Cała inspekcja: nagłówek, migawka formularza, odpowiedzi z pomiarami i uwagi.
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<InspectionResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
