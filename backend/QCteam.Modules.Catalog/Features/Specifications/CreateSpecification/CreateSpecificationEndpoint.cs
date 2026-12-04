using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.CreateSpecification;

[Route("api/specifications")]
public class CreateSpecificationEndpoint : ApiControllerBase
{
    private readonly CreateSpecificationHandler _handler;

    public CreateSpecificationEndpoint(CreateSpecificationHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(SpecificationResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<SpecificationResponse>> Create(SpecificationRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/specifications/{result.Value!.Id}", result.Value);
    }
}
