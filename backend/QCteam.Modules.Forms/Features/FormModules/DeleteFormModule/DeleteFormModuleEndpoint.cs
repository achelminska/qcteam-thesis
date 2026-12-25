using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormModules.DeleteFormModule;

[Route("api/form-modules")]
public class DeleteFormModuleEndpoint : ApiControllerBase
{
    private readonly DeleteFormModuleHandler _handler;

    public DeleteFormModuleEndpoint(DeleteFormModuleHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => ToActionResult(await _handler.HandleAsync(id));
}
