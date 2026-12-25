using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormModuleDefects.CreateFormModuleDefect;

[Route("api/form-modules/{moduleId:guid}/defects")]
public class CreateFormModuleDefectEndpoint : ApiControllerBase
{
    private readonly CreateFormModuleDefectHandler _handler;

    public CreateFormModuleDefectEndpoint(CreateFormModuleDefectHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(FormModuleDefectResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<FormModuleDefectResponse>> Create(Guid moduleId, FormModuleDefectRequest request)
    {
        var result = await _handler.HandleAsync(moduleId, request);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/form-module-defects/{result.Value!.Id}", result.Value);
    }
}
