using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DefectTypes.ListDefectTypes;

public class ListDefectTypesHandler
{
    private readonly IDefectTypeService _service;

    public ListDefectTypesHandler(IDefectTypeService service) => _service = service;

    public Task<Result<List<DefectTypeResponse>>> HandleAsync(bool includeInactive, CancellationToken ct)
        => _service.ListAsync(includeInactive, ct);
}
