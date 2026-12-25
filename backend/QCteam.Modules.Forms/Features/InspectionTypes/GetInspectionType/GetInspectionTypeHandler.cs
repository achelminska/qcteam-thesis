using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.InspectionTypes.GetInspectionType;

public class GetInspectionTypeHandler
{
    private readonly IInspectionTypeService _service;

    public GetInspectionTypeHandler(IInspectionTypeService service) => _service = service;

    public Task<Result<InspectionTypeResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
