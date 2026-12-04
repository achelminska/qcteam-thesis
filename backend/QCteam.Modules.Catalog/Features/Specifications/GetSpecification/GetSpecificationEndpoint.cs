using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.GetSpecification;

[Route("api/specifications")]
public class GetSpecificationEndpoint : ApiControllerBase
{
    private readonly GetSpecificationHandler _handler;

    public GetSpecificationEndpoint(GetSpecificationHandler handler) => _handler = handler;

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpecificationResponse>> Get(Guid id, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, ct));
}
