using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.ListTemporarySpecifications;

[Route("api/temporary-specifications")]
public class ListTemporarySpecificationsEndpoint : ApiControllerBase
{
    private readonly ListTemporarySpecificationsHandler _handler;

    public ListTemporarySpecificationsEndpoint(ListTemporarySpecificationsHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<TemporarySpecificationResponse>>> List(Guid? productId, Guid? categoryId, bool includeEnded, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(productId, categoryId, includeEnded, ct));
}
