using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormFields.UpdateFormField;

[Route("api/form-fields")]
public class UpdateFormFieldEndpoint : ApiControllerBase
{
    private readonly UpdateFormFieldHandler _handler;

    public UpdateFormFieldEndpoint(UpdateFormFieldHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FormFieldResponse>> Update(Guid id, FormFieldRequest request)
        => ToActionResult(await _handler.HandleAsync(id, request));
}
