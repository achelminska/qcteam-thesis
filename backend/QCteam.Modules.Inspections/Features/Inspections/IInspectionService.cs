using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections;

public interface IInspectionService
{
    Task<Result<InspectionResponse>> CreateAsync(Guid userId, CreateInspectionRequest request);
    Task<Result<InspectionResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<InspectionSummary>>> ListAsync(InspectionFilter filter, Guid userId, CancellationToken ct);
    Task<Result<InspectionResponse>> SaveAsync(Guid id, Guid userId, bool isHead, SaveInspectionRequest request);
    Task<Result<InspectionResponse>> CompleteAsync(Guid id, Guid userId, bool isHead, CompleteInspectionRequest request);
    Task<Result> CancelAsync(Guid id, Guid userId, bool isHead);
    Task<Result> DeleteAsync(Guid id, Guid userId, bool isHead);
    Task<Result> RestoreAsync(Guid id, Guid userId, bool isHead);
}
