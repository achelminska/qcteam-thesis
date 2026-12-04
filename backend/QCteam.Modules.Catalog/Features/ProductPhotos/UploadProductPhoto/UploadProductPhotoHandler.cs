using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.UploadProductPhoto;

public class UploadProductPhotoHandler
{
    private readonly IProductPhotoService _service;

    public UploadProductPhotoHandler(IProductPhotoService service) => _service = service;

    public async Task<Result<ProductPhotoResponse>> HandleAsync(Guid productId, ProductPhotoUpload upload, CancellationToken ct)
    {
        if (upload.Length <= 0)
            return Error.Validation("file_required", "Plik jest wymagany.");

        if (upload.Length > ImageFormat.MaxBytes)
            return Error.Validation("file_too_large", "Zdjęcie może mieć maksymalnie 5 MB.");

        if (!ImageFormat.AllowedContentTypes.Contains(upload.ContentType, StringComparer.OrdinalIgnoreCase))
            return Error.Validation("file_type_not_allowed", "Dozwolone formaty zdjęć: JPEG, PNG, WebP.");

        return await _service.UploadAsync(productId, upload, ct);
    }
}
