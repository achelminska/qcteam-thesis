using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes;

public interface IDefectTypeService
{
    Task<Result<DefectTypeResponse>> CreateAsync(DefectTypeRequest request, CancellationToken ct);
    Task<Result<DefectTypeResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<DefectTypeResponse>>> ListAsync(bool includeInactive, CancellationToken ct);
    Task<Result<DefectTypeResponse>> UpdateAsync(Guid id, DefectTypeRequest request, CancellationToken ct);
    Task<Result> DeactivateAsync(Guid id, CancellationToken ct);
    Task<Result> ActivateAsync(Guid id, CancellationToken ct);
}
