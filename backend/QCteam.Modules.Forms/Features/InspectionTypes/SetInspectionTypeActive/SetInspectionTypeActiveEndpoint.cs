using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.InspectionTypes.SetInspectionTypeActive;

[Route("api/inspection-types")]
public class SetInspectionTypeActiveEndpoint : ApiControllerBase
{
    private readonly SetInspectionTypeActiveHandler _handler;

    public SetInspectionTypeActiveEndpoint(SetInspectionTypeActiveHandler handler) => _handler = handler;

    // Włącza (isActive: true) albo wyłącza (isActive: false) rekord. Zmieniamy jedno pole, więc PATCH, nie PUT.
    [Authorize(Roles = AuthRoles.Head)]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> SetActive(Guid id, SetActiveRequest request)
        => ToActionResult(await _handler.HandleAsync(id, request));
}
