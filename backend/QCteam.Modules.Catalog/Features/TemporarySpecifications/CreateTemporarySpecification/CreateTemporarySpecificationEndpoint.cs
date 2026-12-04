using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.CreateTemporarySpecification;

[Route("api/temporary-specifications")]
public class CreateTemporarySpecificationEndpoint : ApiControllerBase
{
    private readonly CreateTemporarySpecificationHandler _handler;

    public CreateTemporarySpecificationEndpoint(CreateTemporarySpecificationHandler handler) => _handler = handler;

    [Authorize(Roles = AuthRoles.Head)]
    [HttpPost]
    [ProducesResponseType(typeof(TemporarySpecificationResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<TemporarySpecificationResponse>> Create(TemporarySpecificationRequest request, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(request, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created($"/api/temporary-specifications/{result.Value!.Id}", result.Value);
    }
}
