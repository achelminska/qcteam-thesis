using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes.DeactivateDefectType;

public class DeactivateDefectTypeHandler
{
    private readonly IDefectTypeService _service;

    public DeactivateDefectTypeHandler(IDefectTypeService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeactivateAsync(id, ct);
}
