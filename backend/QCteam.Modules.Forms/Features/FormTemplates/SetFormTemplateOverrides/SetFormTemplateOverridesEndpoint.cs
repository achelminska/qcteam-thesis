using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormTemplates.SetFormTemplateOverrides;

[Route("api/form-templates")]
public class SetFormTemplateOverridesEndpoint : ApiControllerBase
{
    private readonly SetFormTemplateOverridesHandler _handler;

    public SetFormTemplateOverridesEndpoint(SetFormTemplateOverridesHandler handler) => _handler = handler;

    // Zastępuje cały Overrides warstwy kategorii albo produktu.
    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}/overrides")]
    [ProducesResponseType(typeof(FormTemplateOverrides), StatusCodes.Status200OK)]
    public async Task<ActionResult<FormTemplateOverrides>> SetOverrides(Guid id, FormTemplateOverrides request)
    {
        var result = await _handler.HandleAsync(id, request);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Ok(result.Value);
    }
}
