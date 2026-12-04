using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Dictionaries.CreateDictionary;

[Route("api/dictionaries")]
public class CreateDictionaryEndpoint : ApiControllerBase
{
    private readonly CreateDictionaryHandler _handler;

    public CreateDictionaryEndpoint(CreateDictionaryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(DictionaryResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<DictionaryResponse>> Create(DictionaryRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/dictionaries/{result.Value!.Id}", result.Value);
    }
}
