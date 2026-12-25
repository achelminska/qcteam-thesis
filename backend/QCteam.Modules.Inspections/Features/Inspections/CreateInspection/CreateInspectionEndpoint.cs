using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Inspections.CreateInspection;

[Route("api/inspections")]
public class CreateInspectionEndpoint : ApiControllerBase
{
    private readonly CreateInspectionHandler _handler;

    public CreateInspectionEndpoint(CreateInspectionHandler handler) => _handler = handler;

    // Rozpoczyna inspekcję jako szkic dla zalogowanego kontrolera.
    [HttpPost]
    [ProducesResponseType(typeof(InspectionResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<InspectionResponse>> Create(CreateInspectionRequest request)
    {
        var result = await _handler.HandleAsync(User.GetUserId(), request);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/inspections/{result.Value!.Id}", result.Value);
    }
}
