using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.ActivateDictionaryItem;

[Route("api/dictionaries/{dictionaryId:guid}/items")]
public class ActivateDictionaryItemEndpoint : ApiControllerBase
{
    private readonly ActivateDictionaryItemHandler _handler;

    public ActivateDictionaryItemEndpoint(ActivateDictionaryItemHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{itemId:guid}/activate")]
    public async Task<IActionResult> Activate(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(dictionaryId, itemId, ct));
}
