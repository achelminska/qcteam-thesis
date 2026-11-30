using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Suppliers.DeactivateSupplier;

[Route("api/suppliers")]
public class DeactivateSupplierEndpoint : ApiControllerBase
{
    private readonly DeactivateSupplierHandler _handler;

    public DeactivateSupplierEndpoint(DeactivateSupplierHandler handler) => _handler = handler;

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
