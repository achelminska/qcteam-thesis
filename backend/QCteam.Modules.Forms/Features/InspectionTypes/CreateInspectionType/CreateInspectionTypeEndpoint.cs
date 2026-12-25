using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.InspectionTypes.CreateInspectionType;

[Route("api/inspection-types")]
public class CreateInspectionTypeEndpoint : ApiControllerBase
{
    private readonly CreateInspectionTypeHandler _handler;

    public CreateInspectionTypeEndpoint(CreateInspectionTypeHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(InspectionTypeResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<InspectionTypeResponse>> Create(InspectionTypeRequest request)
    {
        var result = await _handler.HandleAsync(request);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/inspection-types/{result.Value!.Id}", result.Value);
    }
}
