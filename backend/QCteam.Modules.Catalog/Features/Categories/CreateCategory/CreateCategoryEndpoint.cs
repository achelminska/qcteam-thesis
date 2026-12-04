using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Categories.CreateCategory;

[Route("api/categories")]
public class CreateCategoryEndpoint : ApiControllerBase
{
    private readonly CreateCategoryHandler _handler;

    public CreateCategoryEndpoint(CreateCategoryHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/categories/{result.Value!.Id}", result.Value);
    }
}
