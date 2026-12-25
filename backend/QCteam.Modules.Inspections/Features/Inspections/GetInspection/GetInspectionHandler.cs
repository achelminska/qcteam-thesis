using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.GetInspection;

public class GetInspectionHandler
{
    private readonly IInspectionService _service;

    public GetInspectionHandler(IInspectionService service) => _service = service;

    public Task<Result<InspectionResponse>> HandleAsync(Guid id, CancellationToken ct) => _service.GetAsync(id, ct);
}
