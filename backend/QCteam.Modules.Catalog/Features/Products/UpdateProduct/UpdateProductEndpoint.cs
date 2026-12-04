using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Products.UpdateProduct;

[Route("api/products")]
public class UpdateProductEndpoint : ApiControllerBase
{
    private readonly UpdateProductHandler _handler;

    public UpdateProductEndpoint(UpdateProductHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> Update(Guid id, ProductRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, request, ct));
}
