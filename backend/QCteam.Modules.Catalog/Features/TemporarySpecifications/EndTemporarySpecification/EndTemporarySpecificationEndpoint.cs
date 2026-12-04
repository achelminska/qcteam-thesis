using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.EndTemporarySpecification;

[Route("api/temporary-specifications")]
public class EndTemporarySpecificationEndpoint : ApiControllerBase
{
    private readonly EndTemporarySpecificationHandler _handler;

    public EndTemporarySpecificationEndpoint(EndTemporarySpecificationHandler handler) => _handler = handler;

    [HttpPost("{id:guid}/end")]
    public async Task<IActionResult> End(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
