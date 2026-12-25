using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Photos.UploadInspectionPhoto;

[Route("api/inspections/{inspectionId:guid}/photos")]
public class UploadInspectionPhotoEndpoint : ApiControllerBase
{
    private readonly UploadInspectionPhotoHandler _handler;

    public UploadInspectionPhotoEndpoint(UploadInspectionPhotoHandler handler) => _handler = handler;

    // Zdjęcie dodaje się osobno od zapisu szkicu (plik jest za duży na JSON), do pola z formularza inspekcji.
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(InspectionPhotoResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<InspectionPhotoResponse>> Upload(Guid inspectionId, [FromForm] UploadInspectionPhotoForm form)
    {
        var file = form.File;
        await using var stream = file.OpenReadStream();

        var result = await _handler.HandleAsync(
            inspectionId, User.GetUserId(), User.IsHead(), form.FieldId,
            new InspectionPhotoUpload(stream, file.ContentType, file.Length));

        if (!result.IsSuccess)
            return Problem(result.Error!);

        return Created(result.Value!.FileUrl, result.Value);
    }
}
