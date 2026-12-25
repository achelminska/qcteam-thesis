using Microsoft.AspNetCore.Mvc;
using QCteam.Modules.Inspections.Domain;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.ListInspections;

[Route("api/inspections")]
public class ListInspectionsEndpoint : ApiControllerBase
{
    private readonly ListInspectionsHandler _handler;

    public ListInspectionsEndpoint(ListInspectionsHandler handler) => _handler = handler;

    // Najnowsze inspekcje (do 200), z filtrami; mine=true pokazuje tylko własne.
    [HttpGet]
    public async Task<ActionResult<List<InspectionSummary>>> List(
        Guid? productId, Guid? inspectionTypeId, InspectionStatus? status, bool mine, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(User.GetUserId(), productId, inspectionTypeId, status, mine, ct));
}
