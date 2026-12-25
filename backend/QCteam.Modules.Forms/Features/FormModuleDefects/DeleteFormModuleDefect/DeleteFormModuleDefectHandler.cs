using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModuleDefects.DeleteFormModuleDefect;

public class DeleteFormModuleDefectHandler
{
    private readonly IFormModuleDefectService _service;

    public DeleteFormModuleDefectHandler(IFormModuleDefectService service) => _service = service;

    public Task<Result> HandleAsync(Guid id) => _service.DeleteAsync(id);
}
