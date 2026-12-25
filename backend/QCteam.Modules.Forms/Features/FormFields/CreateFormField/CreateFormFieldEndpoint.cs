using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormFields.CreateFormField;

[Route("api/form-modules/{moduleId:guid}/fields")]
public class CreateFormFieldEndpoint : ApiControllerBase
{
    private readonly CreateFormFieldHandler _handler;

    public CreateFormFieldEndpoint(CreateFormFieldHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(FormFieldResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<FormFieldResponse>> Create(Guid moduleId, FormFieldRequest request)
    {
        var result = await _handler.HandleAsync(moduleId, request);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/form-fields/{result.Value!.Id}", result.Value);
    }
}
