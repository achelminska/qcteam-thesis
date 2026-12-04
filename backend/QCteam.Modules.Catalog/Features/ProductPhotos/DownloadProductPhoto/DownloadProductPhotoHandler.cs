using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.DownloadProductPhoto;

public class DownloadProductPhotoHandler
{
    private readonly IProductPhotoService _service;

    public DownloadProductPhotoHandler(IProductPhotoService service) => _service = service;

    public Task<Result<ProductPhotoFile>> HandleAsync(Guid productId, Guid photoId, bool thumbnail, CancellationToken ct)
        => _service.GetFileAsync(productId, photoId, thumbnail, ct);
}
