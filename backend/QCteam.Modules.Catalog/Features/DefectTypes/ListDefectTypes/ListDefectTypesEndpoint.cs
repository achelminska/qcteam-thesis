using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DefectTypes.ListDefectTypes;

[Route("api/defect-types")]
public class ListDefectTypesEndpoint : ApiControllerBase
{
    private readonly ListDefectTypesHandler _handler;

    public ListDefectTypesEndpoint(ListDefectTypesHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<DefectTypeResponse>>> List(bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(includeInactive, ct));
}
