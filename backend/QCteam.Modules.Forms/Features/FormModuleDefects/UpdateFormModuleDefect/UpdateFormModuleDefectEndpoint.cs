using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormModuleDefects.UpdateFormModuleDefect;

[Route("api/form-module-defects")]
public class UpdateFormModuleDefectEndpoint : ApiControllerBase
{
    private readonly UpdateFormModuleDefectHandler _handler;

    public UpdateFormModuleDefectEndpoint(UpdateFormModuleDefectHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FormModuleDefectResponse>> Update(Guid id, FormModuleDefectRequest request)
        => ToActionResult(await _handler.HandleAsync(id, request));
}
