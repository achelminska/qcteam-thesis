using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Forms.Features.FormTemplates.SetFormTemplateActive;

[Route("api/form-templates")]
public class SetFormTemplateActiveEndpoint : ApiControllerBase
{
    private readonly SetFormTemplateActiveHandler _handler;

    public SetFormTemplateActiveEndpoint(SetFormTemplateActiveHandler handler) => _handler = handler;

    // Włącza (isActive: true) albo wyłącza (isActive: false) rekord. Zmieniamy jedno pole, więc PATCH, nie PUT.
    [Authorize(Roles = AuthRoles.Head)]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> SetActive(Guid id, SetActiveRequest request)
        => ToActionResult(await _handler.HandleAsync(id, request));
}
