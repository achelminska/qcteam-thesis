using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormModules.CreateFormModule;

[Route("api/form-templates/{templateId:guid}/modules")]
public class CreateFormModuleEndpoint : ApiControllerBase
{
    private readonly CreateFormModuleHandler _handler;

    public CreateFormModuleEndpoint(CreateFormModuleHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(FormModuleResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<FormModuleResponse>> Create(Guid templateId, FormModuleRequest request)
    {
        var result = await _handler.HandleAsync(templateId, request);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/form-templates/{templateId}", result.Value);
    }
}
