using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormTemplates.CreateFormTemplate;

[Route("api/form-templates")]
public class CreateFormTemplateEndpoint : ApiControllerBase
{
    private readonly CreateFormTemplateHandler _handler;

    public CreateFormTemplateEndpoint(CreateFormTemplateHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(FormTemplateSummary), StatusCodes.Status201Created)]
    public async Task<ActionResult<FormTemplateSummary>> Create(FormTemplateRequest request)
    {
        var result = await _handler.HandleAsync(request);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/form-templates/{result.Value!.Id}", result.Value);
    }
}
