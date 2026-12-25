using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormTemplates.ListFormTemplates;

[Route("api/form-templates")]
public class ListFormTemplatesEndpoint : ApiControllerBase
{
    private readonly ListFormTemplatesHandler _handler;

    public ListFormTemplatesEndpoint(ListFormTemplatesHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<FormTemplateSummary>>> List(Guid? inspectionTypeId, bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(inspectionTypeId, includeInactive, ct));
}
