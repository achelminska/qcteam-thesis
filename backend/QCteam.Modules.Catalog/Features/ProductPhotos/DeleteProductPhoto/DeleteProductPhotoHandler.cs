using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.DeleteProductPhoto;

public class DeleteProductPhotoHandler
{
    private readonly IProductPhotoService _service;

    public DeleteProductPhotoHandler(IProductPhotoService service) => _service = service;

    public Task<Result> HandleAsync(Guid productId, Guid photoId, CancellationToken ct)
        => _service.DeleteAsync(productId, photoId, ct);
}
