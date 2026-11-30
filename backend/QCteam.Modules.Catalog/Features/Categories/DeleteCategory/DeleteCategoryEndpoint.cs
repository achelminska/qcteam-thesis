using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Categories.DeleteCategory;

[Route("api/categories")]
public class DeleteCategoryEndpoint : ApiControllerBase
{
    private readonly DeleteCategoryHandler _handler;

    public DeleteCategoryEndpoint(DeleteCategoryHandler handler) => _handler = handler;

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
