using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModules.CreateFormModule;

public class CreateFormModuleHandler
{
    private readonly IFormModuleService _service;

    public CreateFormModuleHandler(IFormModuleService service) => _service = service;

    public async Task<Result<FormModuleResponse>> HandleAsync(Guid templateId, FormModuleRequest request)
    {
        var error = FormModuleRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(templateId, request);
    }
}
