using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormTemplates.GetFormTemplate;

[Route("api/form-templates")]
public class GetFormTemplateEndpoint : ApiControllerBase
{
    private readonly GetFormTemplateHandler _handler;

    public GetFormTemplateEndpoint(GetFormTemplateHandler handler) => _handler = handler;

    // Cały szablon: moduły z polami, we właściwej kolejności.
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FormTemplateResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
