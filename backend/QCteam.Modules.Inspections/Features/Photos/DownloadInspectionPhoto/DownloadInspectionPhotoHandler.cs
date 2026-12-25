using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Photos.DownloadInspectionPhoto;

public class DownloadInspectionPhotoHandler
{
    private readonly IInspectionPhotoService _service;

    public DownloadInspectionPhotoHandler(IInspectionPhotoService service) => _service = service;

    public Task<Result<InspectionPhotoFile>> HandleAsync(Guid inspectionId, Guid photoId, bool thumbnail, CancellationToken ct)
        => _service.GetFileAsync(inspectionId, photoId, thumbnail, ct);
}
