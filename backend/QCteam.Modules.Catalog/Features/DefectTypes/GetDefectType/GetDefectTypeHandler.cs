using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes.GetDefectType;

public class GetDefectTypeHandler
{
    private readonly IDefectTypeService _service;

    public GetDefectTypeHandler(IDefectTypeService service) => _service = service;

    public Task<Result<DefectTypeResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
