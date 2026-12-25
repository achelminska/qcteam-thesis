using Microsoft.AspNetCore.Mvc;
using QCteam.SharedKernel.Http;

namespace QCteam.Modules.Inspections.Features.Photos.DeleteInspectionPhoto;

[Route("api/inspections/{inspectionId:guid}/photos/{photoId:guid}")]
public class DeleteInspectionPhotoEndpoint : ApiControllerBase
{
    private readonly DeleteInspectionPhotoHandler _handler;

    public DeleteInspectionPhotoEndpoint(DeleteInspectionPhotoHandler handler) => _handler = handler;

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid inspectionId, Guid photoId)
        => ToActionResult(await _handler.HandleAsync(inspectionId, photoId, User.GetUserId(), User.IsHead()));
}
