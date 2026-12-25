using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.RestoreInspection;

public class RestoreInspectionHandler
{
    private readonly IInspectionService _service;

    public RestoreInspectionHandler(IInspectionService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, Guid userId, bool isHead) => _service.RestoreAsync(id, userId, isHead);
}
