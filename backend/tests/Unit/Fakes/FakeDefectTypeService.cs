using QCteam.Modules.Catalog.Features.DefectTypes;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeDefectTypeService : IDefectTypeService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<DefectTypeResponse>> CreateAsync(DefectTypeRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<DefectTypeResponse>>(ToResponse(request));
    }

    public Task<Result<DefectTypeResponse>> UpdateAsync(Guid id, DefectTypeRequest request, CancellationToken ct)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<DefectTypeResponse>>(ToResponse(request));
    }

    public Task<Result<DefectTypeResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<DefectTypeResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    private static DefectTypeResponse ToResponse(DefectTypeRequest r) => new(
        Guid.NewGuid(), r.ParentId, r.Name, r.Tolerance, r.CategoryId, r.ProductId,
        true, DateTime.UtcNow, DateTime.UtcNow, null);
}
