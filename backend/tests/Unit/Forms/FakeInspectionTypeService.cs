using QCteam.Modules.Forms.Features.InspectionTypes;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeInspectionTypeService : IInspectionTypeService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<InspectionTypeResponse>> CreateAsync(InspectionTypeRequest request)
    {
        CreateCalled = true;
        return Task.FromResult<Result<InspectionTypeResponse>>(ToResponse(request));
    }

    public Task<Result<InspectionTypeResponse>> UpdateAsync(Guid id, InspectionTypeRequest request)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<InspectionTypeResponse>>(ToResponse(request));
    }

    public Task<Result<InspectionTypeResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<InspectionTypeResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid id)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid id)
        => throw new NotImplementedException();

    private static InspectionTypeResponse ToResponse(InspectionTypeRequest r) => new(
        Guid.NewGuid(), r.Name, r.Description, r.Color, r.SortOrder, r.AutoAccept, r.AllowedByDefault,
        r.HasSummaryStep, r.ReasonMode, r.Reasons ?? new List<string>(),
        true, DateTime.UtcNow, DateTime.UtcNow, null);
}
