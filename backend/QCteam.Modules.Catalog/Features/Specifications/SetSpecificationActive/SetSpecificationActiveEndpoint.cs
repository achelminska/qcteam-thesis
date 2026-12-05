using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.SetSpecificationActive;

[Route("api/specifications")]
public class SetSpecificationActiveEndpoint : ApiControllerBase
{
    private readonly SetSpecificationActiveHandler _handler;

    public SetSpecificationActiveEndpoint(SetSpecificationActiveHandler handler) => _handler = handler;

    // Włącza (isActive: true) albo wyłącza (isActive: false) rekord. Zmieniamy jedno pole, więc PATCH, nie PUT.
    [Authorize(Roles = AuthRoles.Head)]
    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> SetActive(Guid id, SetActiveRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, request, ct));
}
