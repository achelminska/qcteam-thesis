using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.Specifications.ListSpecifications;

[Route("api/specifications")]
public class ListSpecificationsEndpoint : ApiControllerBase
{
    private readonly ListSpecificationsHandler _handler;

    public ListSpecificationsEndpoint(ListSpecificationsHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<SpecificationResponse>>> List(Guid? productId, Guid? categoryId, bool includeInactive, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(productId, categoryId, includeInactive, ct));
}
