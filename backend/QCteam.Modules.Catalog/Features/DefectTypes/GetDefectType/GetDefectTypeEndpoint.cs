using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DefectTypes.GetDefectType;

[Route("api/defect-types")]
public class GetDefectTypeEndpoint : ApiControllerBase
{
    private readonly GetDefectTypeHandler _handler;

    public GetDefectTypeEndpoint(GetDefectTypeHandler handler) => _handler = handler;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DefectTypeResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
