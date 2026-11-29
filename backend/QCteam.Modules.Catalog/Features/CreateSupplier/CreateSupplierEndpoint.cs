using Microsoft.AspNetCore.Mvc;
using QCteam.Modules.Catalog.Features.Contracts;
using QCteam.SharedKernel.Http;
using Microsoft.AspNetCore.Http;

namespace QCteam.Modules.Catalog.Features.CreateSupplier;

[Route("api/suppliers")]
public class CreateSupplierEndpoint : ApiControllerBase
{
    private readonly CreateSupplierHandler _handler;

    public CreateSupplierEndpoint(CreateSupplierHandler handler) => _handler = handler;

    [HttpPost]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<SupplierResponse>> Create(SupplierRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(request, ct);
        
        if (!result.IsSuccess)
            return Problem(result.Error);

        return Created($"/api/suppliers/{result.Value.Id}", result.Value);
    }
}