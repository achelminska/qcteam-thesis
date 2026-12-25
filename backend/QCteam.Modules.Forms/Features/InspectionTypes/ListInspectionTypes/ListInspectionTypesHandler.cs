using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.InspectionTypes.ListInspectionTypes;

public class ListInspectionTypesHandler
{
    private readonly IInspectionTypeService _service;

    public ListInspectionTypesHandler(IInspectionTypeService service) => _service = service;

    public Task<Result<List<InspectionTypeResponse>>> HandleAsync(bool includeInactive, CancellationToken ct)
        => _service.ListAsync(includeInactive, ct);
}
