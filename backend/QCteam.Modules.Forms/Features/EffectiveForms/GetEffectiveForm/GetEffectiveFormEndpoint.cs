using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.EffectiveForms.GetEffectiveForm;

[Route("api/forms")]
public class GetEffectiveFormEndpoint : ApiControllerBase
{
    private readonly GetEffectiveFormHandler _handler;

    public GetEffectiveFormEndpoint(GetEffectiveFormHandler handler) => _handler = handler;

    // Formularz złożony z warstw dla typu inspekcji i produktu (albo kategorii; bez obu: sama warstwa globalna).
    [HttpGet("effective")]
    [ProducesResponseType(typeof(EffectiveFormResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<EffectiveFormResponse>> Get(Guid inspectionTypeId, Guid? categoryId, Guid? productId, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(inspectionTypeId, categoryId, productId, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Ok(result.Value);
    }
}
