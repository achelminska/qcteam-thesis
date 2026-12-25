using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.CancelInspection;

public class CancelInspectionHandler
{
    private readonly IInspectionService _service;

    public CancelInspectionHandler(IInspectionService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, Guid userId, bool isHead) => _service.CancelAsync(id, userId, isHead);
}
