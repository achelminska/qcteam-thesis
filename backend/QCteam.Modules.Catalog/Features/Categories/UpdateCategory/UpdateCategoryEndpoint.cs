using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Categories.UpdateCategory;

[Route("api/categories")]
public class UpdateCategoryEndpoint : ApiControllerBase
{
    private readonly UpdateCategoryHandler _handler;

    public UpdateCategoryEndpoint(UpdateCategoryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CategoryResponse>> Update(Guid id, CategoryRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, request, ct));
}
