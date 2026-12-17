using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes;

public interface IDefectTypeService
{
    Task<Result<DefectTypeResponse>> CreateAsync(DefectTypeRequest request);
    Task<Result<DefectTypeResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<DefectTypeResponse>>> ListAsync(bool includeInactive, CancellationToken ct);
    Task<Result<DefectTypeResponse>> UpdateAsync(Guid id, DefectTypeRequest request);
    Task<Result> DeactivateAsync(Guid id);
    Task<Result> ActivateAsync(Guid id);
}
