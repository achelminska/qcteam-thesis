using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.InspectionTypes.ListInspectionTypes;

[Route("api/inspection-types")]
public class ListInspectionTypesEndpoint : ApiControllerBase
{
    private readonly ListInspectionTypesHandler _handler;

    public ListInspectionTypesEndpoint(ListInspectionTypesHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<InspectionTypeResponse>>> List(bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(includeInactive, ct));
}
