using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModules.DeleteFormModule;

public class DeleteFormModuleHandler
{
    private readonly IFormModuleService _service;

    public DeleteFormModuleHandler(IFormModuleService service) => _service = service;

    public Task<Result> HandleAsync(Guid id) => _service.DeleteAsync(id);
}
