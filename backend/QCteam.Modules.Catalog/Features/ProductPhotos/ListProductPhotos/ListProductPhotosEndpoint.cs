using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.ListProductPhotos;

[Route("api/products/{productId:guid}/photos")]
public class ListProductPhotosEndpoint : ApiControllerBase
{
    private readonly ListProductPhotosHandler _handler;

    public ListProductPhotosEndpoint(ListProductPhotosHandler handler) => _handler = handler;

    [HttpGet]
    public async Task<ActionResult<List<ProductPhotoResponse>>> List(Guid productId, CancellationToken ct)
        => ToActionResult(await _handler.HandleAsync(productId, ct));
}
