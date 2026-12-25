using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Photos;

public interface IInspectionPhotoService
{
    Task<Result<InspectionPhotoResponse>> UploadAsync(Guid inspectionId, Guid userId, bool isHead, Guid fieldId, InspectionPhotoUpload upload);
    Task<Result<InspectionPhotoFile>> GetFileAsync(Guid inspectionId, Guid photoId, bool thumbnail, CancellationToken ct);
    Task<Result> DeleteAsync(Guid inspectionId, Guid photoId, Guid userId, bool isHead);
}
