using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Categories.ListCategories;

[Route("api/categories")]
public class ListCategoriesEndpoint : ApiControllerBase
{
    private readonly ListCategoriesHandler _handler;

    public ListCategoriesEndpoint(ListCategoriesHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> List(bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(includeInactive, ct));
}
