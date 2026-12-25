using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Photos.DownloadInspectionPhoto;

// Pliki są dostępne tylko po zalogowaniu (ApiControllerBase ma [Authorize]), bez publicznych linków.
[Route("api/inspections/{inspectionId:guid}/photos/{photoId:guid}")]
public class DownloadInspectionPhotoEndpoint : ApiControllerBase
{
    private readonly DownloadInspectionPhotoHandler _handler;

    public DownloadInspectionPhotoEndpoint(DownloadInspectionPhotoHandler handler) => _handler = handler;

    [HttpGet("file")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<IActionResult> GetFile(Guid inspectionId, Guid photoId, CancellationToken ct)
        => Serve(inspectionId, photoId, thumbnail: false, ct);

    [HttpGet("thumbnail")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<IActionResult> GetThumbnail(Guid inspectionId, Guid photoId, CancellationToken ct)
        => Serve(inspectionId, photoId, thumbnail: true, ct);

    private async Task<IActionResult> Serve(Guid inspectionId, Guid photoId, bool thumbnail, CancellationToken ct)
    {
        var result = await _handler.HandleAsync(inspectionId, photoId, thumbnail, ct);

        if (!result.IsSuccess)
            return Problem(result.Error!);

        // File() sam zamknie strumień po wysłaniu
        return File(result.Value!.Content, result.Value.ContentType);
    }
}
