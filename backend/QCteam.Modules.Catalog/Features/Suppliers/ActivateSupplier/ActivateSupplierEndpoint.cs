using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Suppliers.ActivateSupplier;

[Route("api/suppliers")]
public class ActivateSupplierEndpoint : ApiControllerBase
{
    private readonly ActivateSupplierHandler _handler;

    public ActivateSupplierEndpoint(ActivateSupplierHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
