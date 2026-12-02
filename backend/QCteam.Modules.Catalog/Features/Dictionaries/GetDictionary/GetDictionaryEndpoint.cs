using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Dictionaries.GetDictionary;

[Route("api/dictionaries")]
public class GetDictionaryEndpoint : ApiControllerBase
{
    private readonly GetDictionaryHandler _handler;

    public GetDictionaryEndpoint(GetDictionaryHandler handler) => _handler = handler;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DictionaryResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
