using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.ListDictionaryItems;

[Route("api/dictionaries/{dictionaryId:guid}/items")]
public class ListDictionaryItemsEndpoint : ApiControllerBase
{
    private readonly ListDictionaryItemsHandler _handler;

    public ListDictionaryItemsEndpoint(ListDictionaryItemsHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<DictionaryItemResponse>>> List(Guid dictionaryId, bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(dictionaryId, includeInactive, ct));
}
