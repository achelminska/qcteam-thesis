using QCteam.Modules.Catalog.Features.Products;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeProductService : IProductService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<ProductResponse>>(ToResponse(request));
    }

    public Task<Result<ProductResponse>> UpdateAsync(Guid id, ProductRequest request, CancellationToken ct)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<ProductResponse>>(ToResponse(request));
    }

    public Task<Result<ProductResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<ProductResponse>>> ListAsync(string? search, bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    private static ProductResponse ToResponse(ProductRequest r) => new(
        Guid.NewGuid(), r.ArticleId, r.Name, r.CategoryId, r.IsBio,
        r.BarcodeCu, r.BarcodeTu, r.CusPerTu, r.PiecesPerCu, r.WeightPerCu, r.ConsumerAppUrl,
        true, DateTime.UtcNow, DateTime.UtcNow, null);
}
