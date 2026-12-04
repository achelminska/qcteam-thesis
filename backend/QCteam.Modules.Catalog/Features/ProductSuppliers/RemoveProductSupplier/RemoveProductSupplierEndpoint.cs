using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.ProductSuppliers.RemoveProductSupplier;

[Route("api/products/{productId:guid}/suppliers")]
public class RemoveProductSupplierEndpoint : ApiControllerBase
{
    private readonly RemoveProductSupplierHandler _handler;

    public RemoveProductSupplierEndpoint(RemoveProductSupplierHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpDelete("{supplierId:guid}")]
    public async Task<IActionResult> Remove(Guid productId, Guid supplierId, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(productId, supplierId, ct));
}
