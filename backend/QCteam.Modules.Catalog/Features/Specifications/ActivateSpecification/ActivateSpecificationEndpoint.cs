using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.ActivateSpecification;

[Route("api/specifications")]
public class ActivateSpecificationEndpoint : ApiControllerBase
{
    private readonly ActivateSpecificationHandler _handler;

    public ActivateSpecificationEndpoint(ActivateSpecificationHandler handler) => _handler = handler;

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
