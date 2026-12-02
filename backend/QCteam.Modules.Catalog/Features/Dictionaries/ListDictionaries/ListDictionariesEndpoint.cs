using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Dictionaries.ListDictionaries;

[Route("api/dictionaries")]
public class ListDictionariesEndpoint : ApiControllerBase
{
    private readonly ListDictionariesHandler _handler;

    public ListDictionariesEndpoint(ListDictionariesHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<DictionaryResponse>>> List(bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(includeInactive, ct));
}
