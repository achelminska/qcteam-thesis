using Microsoft.AspNetCore.Mvc;
using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.DeleteSupplier;

[Route("api/suppliers")]
public class DeleteSupplierEndpoint : ApiControllerBase
{
    private readonly DeleteSupplierHandler _handler;

    public DeleteSupplierEndpoint(DeleteSupplierHandler handler) => _handler = handler;

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}