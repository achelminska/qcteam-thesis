using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Dictionaries.ActivateDictionary;

[Route("api/dictionaries")]
public class ActivateDictionaryEndpoint : ApiControllerBase
{
    private readonly ActivateDictionaryHandler _handler;

    public ActivateDictionaryEndpoint(ActivateDictionaryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
