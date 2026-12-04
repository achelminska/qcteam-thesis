using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.GetTemporarySpecification;

[Route("api/temporary-specifications")]
public class GetTemporarySpecificationEndpoint : ApiControllerBase
{
    private readonly GetTemporarySpecificationHandler _handler;

    public GetTemporarySpecificationEndpoint(GetTemporarySpecificationHandler handler) => _handler = handler;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TemporarySpecificationResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
