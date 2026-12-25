using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.InspectionTypes.UpdateInspectionType;

[Route("api/inspection-types")]
public class UpdateInspectionTypeEndpoint : ApiControllerBase
{
    private readonly UpdateInspectionTypeHandler _handler;

    public UpdateInspectionTypeEndpoint(UpdateInspectionTypeHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<InspectionTypeResponse>> Update(Guid id, InspectionTypeRequest request)
        => ToActionResult(await _handler.HandleAsync(id, request));
}
