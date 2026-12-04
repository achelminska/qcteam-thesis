using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.UpdateSpecification;

[Route("api/specifications")]
public class UpdateSpecificationEndpoint : ApiControllerBase
{
    private readonly UpdateSpecificationHandler _handler;

    public UpdateSpecificationEndpoint(UpdateSpecificationHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SpecificationResponse>> Update(Guid id, SpecificationRequest request, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(id, request, ct));
}
