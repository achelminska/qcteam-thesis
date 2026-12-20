using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.UploadProductPhoto;

public class UploadProductPhotoHandler
{
    private readonly IProductPhotoService _service;

    public UploadProductPhotoHandler(IProductPhotoService service) => _service = service;

    public async Task<Result<ProductPhotoResponse>> HandleAsync(Guid productId, ProductPhotoUpload upload)
    {
        if (upload.Length <= 0)
            return Error.Validation("file_required", "File is required.");

        if (upload.Length > ImageFormat.MaxBytes)
            return Error.Validation("file_too_large", "A photo can be at most 5 MB.");

        if (!ImageFormat.AllowedContentTypes.Contains(upload.ContentType, StringComparer.OrdinalIgnoreCase))
            return Error.Validation("file_type_not_allowed", "Allowed photo formats: JPEG, PNG, WebP.");

        return await _service.UploadAsync(productId, upload);
    }
}
