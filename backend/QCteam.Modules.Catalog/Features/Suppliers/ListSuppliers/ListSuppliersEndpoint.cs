using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Suppliers.ListSuppliers;

[Route("api/suppliers")]
public class ListSuppliersEndpoint : ApiControllerBase
{
    private readonly ListSuppliersHandler _handler;

    public ListSuppliersEndpoint(ListSuppliersHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<SupplierResponse>>> List(string? search, bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(search, includeInactive, ct));
}
