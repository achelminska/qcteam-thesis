using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormModuleDefects.DeleteFormModuleDefect;

[Route("api/form-module-defects")]
public class DeleteFormModuleDefectEndpoint : ApiControllerBase
{
    private readonly DeleteFormModuleDefectHandler _handler;

    public DeleteFormModuleDefectEndpoint(DeleteFormModuleDefectHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => ToActionResult(await _handler.HandleAsync(id));
}
