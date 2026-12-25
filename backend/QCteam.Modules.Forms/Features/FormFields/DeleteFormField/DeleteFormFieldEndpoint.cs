using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormFields.DeleteFormField;

[Route("api/form-fields")]
public class DeleteFormFieldEndpoint : ApiControllerBase
{
    private readonly DeleteFormFieldHandler _handler;

    public DeleteFormFieldEndpoint(DeleteFormFieldHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => ToActionResult(await _handler.HandleAsync(id));
}
