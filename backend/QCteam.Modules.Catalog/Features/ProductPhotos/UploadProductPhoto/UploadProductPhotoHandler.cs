using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.UploadProductPhoto;

public class UploadProductPhotoHandler
{
    private readonly IProductPhotoService _service;

    public UploadProductPhotoHandler(IProductPhotoService service) => _service = service;

    public async Task<Result<ProductPhotoResponse>> HandleAsync(Guid productId, ProductPhotoUpload upload)
    {
        var error = ImageUploads.Check(upload.Length, upload.ContentType);
        if (error is not null)
            return error;

        return await _service.UploadAsync(productId, upload);
    }
}
