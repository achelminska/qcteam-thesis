using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.DeleteInspection;

public class DeleteInspectionHandler
{
    private readonly IInspectionService _service;

    public DeleteInspectionHandler(IInspectionService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, Guid userId, bool isHead) => _service.DeleteAsync(id, userId, isHead);
}
