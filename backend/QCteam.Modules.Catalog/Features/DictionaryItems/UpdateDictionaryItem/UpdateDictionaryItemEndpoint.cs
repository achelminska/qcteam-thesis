using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.UpdateDictionaryItem;

[Route("api/dictionaries/{dictionaryId:guid}/items")]
public class UpdateDictionaryItemEndpoint : ApiControllerBase
{
    private readonly UpdateDictionaryItemHandler _handler;

    public UpdateDictionaryItemEndpoint(UpdateDictionaryItemHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{itemId:guid}")]
    public async Task<ActionResult<DictionaryItemResponse>> Update(Guid dictionaryId, Guid itemId, DictionaryItemRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(dictionaryId, itemId, request, ct));
}
