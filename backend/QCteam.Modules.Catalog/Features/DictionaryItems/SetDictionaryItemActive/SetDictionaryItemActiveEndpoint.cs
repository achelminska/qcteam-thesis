using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DictionaryItems.SetDictionaryItemActive;

[Route("api/dictionaries/{dictionaryId:guid}/items")]
public class SetDictionaryItemActiveEndpoint : ApiControllerBase
{
    private readonly SetDictionaryItemActiveHandler _handler;

    public SetDictionaryItemActiveEndpoint(SetDictionaryItemActiveHandler handler) => _handler = handler;

    // Włącza (isActive: true) albo wyłącza (isActive: false) rekord. Zmieniamy jedno pole, więc PATCH, nie PUT.
    [Authorize(Roles = AuthRoles.Head)]
    [HttpPatch("{itemId:guid}")]
    public async Task<IActionResult> SetActive(Guid dictionaryId, Guid itemId, SetActiveRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(dictionaryId, itemId, request, ct));
}
