using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.InspectionTypes;

public interface IInspectionTypeService
{
    Task<Result<InspectionTypeResponse>> CreateAsync(InspectionTypeRequest request);
    Task<Result<InspectionTypeResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<InspectionTypeResponse>>> ListAsync(bool includeInactive, CancellationToken ct);
    Task<Result<InspectionTypeResponse>> UpdateAsync(Guid id, InspectionTypeRequest request);
    Task<Result> DeactivateAsync(Guid id);
    Task<Result> ActivateAsync(Guid id);
}
