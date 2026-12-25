using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModules.UpdateFormModule;

public class UpdateFormModuleHandler
{
    private readonly IFormModuleService _service;

    public UpdateFormModuleHandler(IFormModuleService service) => _service = service;

    public async Task<Result<FormModuleResponse>> HandleAsync(Guid id, FormModuleRequest request)
    {
        var error = FormModuleRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.UpdateAsync(id, request);
    }
}
