using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormModules.UpdateFormModule;

[Route("api/form-modules")]
public class UpdateFormModuleEndpoint : ApiControllerBase
{
    private readonly UpdateFormModuleHandler _handler;

    public UpdateFormModuleEndpoint(UpdateFormModuleHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FormModuleResponse>> Update(Guid id, FormModuleRequest request)
        => ToActionResult(await _handler.HandleAsync(id, request));
}
