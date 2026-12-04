using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.DeactivateDictionaryItem;

[Route("api/dictionaries/{dictionaryId:guid}/items")]
public class DeactivateDictionaryItemEndpoint : ApiControllerBase
{
    private readonly DeactivateDictionaryItemHandler _handler;

    public DeactivateDictionaryItemEndpoint(DeactivateDictionaryItemHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{itemId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(dictionaryId, itemId, ct));
}
