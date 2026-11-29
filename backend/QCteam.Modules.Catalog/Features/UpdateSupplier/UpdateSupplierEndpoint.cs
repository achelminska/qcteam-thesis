using Microsoft.AspNetCore.Mvc;
using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.UpdateSupplier;

[Route("api/suppliers")]
public class UpdateSupplierEndpoint : ApiControllerBase
{
    private readonly UpdateSupplierHandler _handler;

    public UpdateSupplierEndpoint(UpdateSupplierHandler handler) => _handler = handler;

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SupplierResponse>> Update(Guid id, SupplierRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, request, ct));
}