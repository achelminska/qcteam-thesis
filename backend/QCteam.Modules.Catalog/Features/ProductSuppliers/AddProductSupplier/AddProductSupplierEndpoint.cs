using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers.AddProductSupplier;

[Route("api/products/{productId:guid}/suppliers")]
public class AddProductSupplierEndpoint : ApiControllerBase
{
    private readonly AddProductSupplierHandler _handler;

    public AddProductSupplierEndpoint(AddProductSupplierHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(ProductSupplierResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ProductSupplierResponse>> Add(Guid productId, ProductSupplierRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(productId, request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/products/{productId}/suppliers", result.Value);
    }
}
