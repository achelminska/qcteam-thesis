using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Dictionaries.DeactivateDictionary;

[Route("api/dictionaries")]
public class DeactivateDictionaryEndpoint : ApiControllerBase
{
    private readonly DeactivateDictionaryHandler _handler;

    public DeactivateDictionaryEndpoint(DeactivateDictionaryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
