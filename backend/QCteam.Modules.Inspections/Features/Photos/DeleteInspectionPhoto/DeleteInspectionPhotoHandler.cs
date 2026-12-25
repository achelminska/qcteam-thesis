using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Photos.DeleteInspectionPhoto;

public class DeleteInspectionPhotoHandler
{
    private readonly IInspectionPhotoService _service;

    public DeleteInspectionPhotoHandler(IInspectionPhotoService service) => _service = service;

    public Task<Result> HandleAsync(Guid inspectionId, Guid photoId, Guid userId, bool isHead)
        => _service.DeleteAsync(inspectionId, photoId, userId, isHead);
}
