using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers.ListProductSuppliers;

[Route("api/products/{productId:guid}/suppliers")]
public class ListProductSuppliersEndpoint : ApiControllerBase
{
    private readonly ListProductSuppliersHandler _handler;

    public ListProductSuppliersEndpoint(ListProductSuppliersHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<ProductSupplierResponse>>> List(Guid productId, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(productId, ct));
}
