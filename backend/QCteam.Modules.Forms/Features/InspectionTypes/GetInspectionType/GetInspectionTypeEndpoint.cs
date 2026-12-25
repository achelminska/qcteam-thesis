using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.InspectionTypes.GetInspectionType;

[Route("api/inspection-types")]
public class GetInspectionTypeEndpoint : ApiControllerBase
{
    private readonly GetInspectionTypeHandler _handler;

    public GetInspectionTypeEndpoint(GetInspectionTypeHandler handler) => _handler = handler;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<InspectionTypeResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
