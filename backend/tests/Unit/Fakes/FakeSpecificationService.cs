using QCteam.Modules.Catalog.Features.Specifications;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeSpecificationService : ISpecificationService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<SpecificationResponse>> CreateAsync(SpecificationRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<SpecificationResponse>>(ToResponse(request));
    }

    public Task<Result<SpecificationResponse>> UpdateAsync(Guid id, SpecificationRequest request, CancellationToken ct)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<SpecificationResponse>>(ToResponse(request));
    }

    public Task<Result<SpecificationResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<SpecificationResponse>>> ListAsync(Guid? productId, Guid? categoryId, bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    private static SpecificationResponse ToResponse(SpecificationRequest r) => new(
        Guid.NewGuid(), r.ProductId, r.CategoryId, r.Name, r.Unit, r.Basis, r.Min, r.Max,
        true, DateTime.UtcNow, DateTime.UtcNow, null);
}
