using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Products.CreateProduct;

[Route("api/products")]
public class CreateProductEndpoint : ApiControllerBase
{
    private readonly CreateProductHandler _handler;

    public CreateProductEndpoint(CreateProductHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/products/{result.Value!.Id}", result.Value);
    }
}
