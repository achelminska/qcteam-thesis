using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos;

public interface IProductPhotoService
{
    Task<Result<ProductPhotoResponse>> UploadAsync(Guid productId, ProductPhotoUpload upload, CancellationToken ct);
    Task<Result<List<ProductPhotoResponse>>> ListAsync(Guid productId, CancellationToken ct);
    Task<Result<ProductPhotoFile>> GetFileAsync(Guid productId, Guid photoId, bool thumbnail, CancellationToken ct);
    Task<Result> DeleteAsync(Guid productId, Guid photoId, CancellationToken ct);
}
