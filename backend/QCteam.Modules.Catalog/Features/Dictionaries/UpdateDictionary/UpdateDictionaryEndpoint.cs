using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Dictionaries.UpdateDictionary;

[Route("api/dictionaries")]
public class UpdateDictionaryEndpoint : ApiControllerBase
{
    private readonly UpdateDictionaryHandler _handler;

    public UpdateDictionaryEndpoint(UpdateDictionaryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DictionaryResponse>> Update(Guid id, DictionaryRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, request, ct));
}
