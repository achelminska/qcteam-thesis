using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.ProductPhotos.ListProductPhotos;

public class ListProductPhotosHandler
{
    private readonly IProductPhotoService _service;

    public ListProductPhotosHandler(IProductPhotoService service) => _service = service;

    public Task<Result<List<ProductPhotoResponse>>> HandleAsync(Guid productId, CancellationToken ct)
        => _service.ListAsync(productId, ct);
}
