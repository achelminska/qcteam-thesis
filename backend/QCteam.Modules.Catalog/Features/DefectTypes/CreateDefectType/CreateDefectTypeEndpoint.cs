using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DefectTypes.CreateDefectType;

[Route("api/defect-types")]
public class CreateDefectTypeEndpoint : ApiControllerBase
{
    private readonly CreateDefectTypeHandler _handler;

    public CreateDefectTypeEndpoint(CreateDefectTypeHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(DefectTypeResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<DefectTypeResponse>> Create(DefectTypeRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/defect-types/{result.Value!.Id}", result.Value);
    }
}
