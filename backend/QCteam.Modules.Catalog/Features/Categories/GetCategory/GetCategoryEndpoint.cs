using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Categories.GetCategory;

[Route("api/categories")]
public class GetCategoryEndpoint : ApiControllerBase
{
    private readonly GetCategoryHandler _handler;

    public GetCategoryEndpoint(GetCategoryHandler handler) => _handler = handler;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
