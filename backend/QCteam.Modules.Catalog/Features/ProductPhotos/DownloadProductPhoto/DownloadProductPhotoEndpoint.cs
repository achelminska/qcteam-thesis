using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.DownloadProductPhoto;

// Pliki są dostępne tylko po zalogowaniu (ApiControllerBase ma [Authorize]), bez publicznych linków.
[Route("api/products/{productId:guid}/photos/{photoId:guid}")]
public class DownloadProductPhotoEndpoint : ApiControllerBase
{
    private readonly DownloadProductPhotoHandler _handler;

    public DownloadProductPhotoEndpoint(DownloadProductPhotoHandler handler) => _handler = handler;

    [HttpGet("file")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<IActionResult> GetFile(Guid productId, Guid photoId, CancellationToken ct)
        => Serve(productId, photoId, thumbnail: false, ct);

    [HttpGet("thumbnail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<IActionResult> GetThumbnail(Guid productId, Guid photoId, CancellationToken ct)
        => Serve(productId, photoId, thumbnail: true, ct);

    private async Task<IActionResult> Serve(Guid productId, Guid photoId, bool thumbnail, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(productId, photoId, thumbnail, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        // File() sam zamknie strumień po wysłaniu
        return File(result.Value!.Content, result.Value.ContentType);
    }
}
