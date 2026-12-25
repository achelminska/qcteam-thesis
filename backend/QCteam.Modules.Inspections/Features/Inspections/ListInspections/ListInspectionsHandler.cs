using QCteam.Modules.Inspections.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.ListInspections;

public class ListInspectionsHandler
{
    private readonly IInspectionService _service;

    public ListInspectionsHandler(IInspectionService service) => _service = service;

    public Task<Result<List<InspectionSummary>>> HandleAsync(
        Guid userId, Guid? productId, Guid? inspectionTypeId, InspectionStatus? status, bool onlyMine, CancellationToken ct)
        => _service.ListAsync(new InspectionFilter(productId, inspectionTypeId, status, onlyMine), userId, ct);
}
