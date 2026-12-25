using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Photos.UploadInspectionPhoto;

public class UploadInspectionPhotoHandler
{
    private readonly IInspectionPhotoService _service;

    public UploadInspectionPhotoHandler(IInspectionPhotoService service) => _service = service;

    public async Task<Result<InspectionPhotoResponse>> HandleAsync(Guid inspectionId, Guid userId, bool isHead, Guid fieldId, InspectionPhotoUpload upload)
    {
        var error = ImageUploads.Check(upload.Length, upload.ContentType);
        if (error is not null)
            return error;

        return await _service.UploadAsync(inspectionId, userId, isHead, fieldId, upload);
    }
}
