using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.CreateDictionaryItem;

[Route("api/dictionaries/{dictionaryId:guid}/items")]
public class CreateDictionaryItemEndpoint : ApiControllerBase
{
    private readonly CreateDictionaryItemHandler _handler;

    public CreateDictionaryItemEndpoint(CreateDictionaryItemHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(DictionaryItemResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<DictionaryItemResponse>> Create(Guid dictionaryId, DictionaryItemRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(dictionaryId, request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/dictionaries/{dictionaryId}/items", result.Value);
    }
}
