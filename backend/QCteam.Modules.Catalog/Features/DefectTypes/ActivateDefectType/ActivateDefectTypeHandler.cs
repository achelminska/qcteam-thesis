using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes.ActivateDefectType;

public class ActivateDefectTypeHandler
{
    private readonly IDefectTypeService _service;

    public ActivateDefectTypeHandler(IDefectTypeService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.ActivateAsync(id, ct);
}
