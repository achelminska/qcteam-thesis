using QCteam.Modules.Catalog.Features.ProductPhotos;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeProductPhotoService : IProductPhotoService
{
    public bool UploadCalled { get; private set; }

    public Task<Result<ProductPhotoResponse>> UploadAsync(Guid productId, ProductPhotoUpload upload, CancellationToken ct)
    {
        UploadCalled = true;
        var id = Guid.NewGuid();
        return Task.FromResult<Result<ProductPhotoResponse>>(new ProductPhotoResponse(
            id, productId, 0, $"/api/products/{productId}/photos/{id}/file", $"/api/products/{productId}/photos/{id}/thumbnail", DateTime.UtcNow));
    }

    public Task<Result<List<ProductPhotoResponse>>> ListAsync(Guid productId, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<ProductPhotoFile>> GetFileAsync(Guid productId, Guid photoId, bool thumbnail, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeleteAsync(Guid productId, Guid photoId, CancellationToken ct)
        => throw new NotImplementedException();
}
