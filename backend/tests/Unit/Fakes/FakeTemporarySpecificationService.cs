using QCteam.Modules.Catalog.Features.TemporarySpecifications;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeTemporarySpecificationService : ITemporarySpecificationService
{
    public bool CreateCalled { get; private set; }

    public Task<Result<TemporarySpecificationResponse>> CreateAsync(TemporarySpecificationRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<TemporarySpecificationResponse>>(new TemporarySpecificationResponse(
            Guid.NewGuid(), request.SpecificationId, request.SpecName, request.ProductId, request.CategoryId,
            request.Min, request.Max, request.Unit, request.Note, request.ExpiresAt,
            null, null, true, DateTime.UtcNow, DateTime.UtcNow));
    }

    public Task<Result<TemporarySpecificationResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<TemporarySpecificationResponse>>> ListAsync(Guid? productId, Guid? categoryId, bool includeEnded, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> EndAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task ExpireOverdueAsync(CancellationToken ct)
        => throw new NotImplementedException();
}
