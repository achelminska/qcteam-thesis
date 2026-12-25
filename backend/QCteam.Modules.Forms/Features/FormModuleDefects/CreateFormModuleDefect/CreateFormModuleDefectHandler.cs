using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModuleDefects.CreateFormModuleDefect;

public class CreateFormModuleDefectHandler
{
    private readonly IFormModuleDefectService _service;

    public CreateFormModuleDefectHandler(IFormModuleDefectService service) => _service = service;

    public async Task<Result<FormModuleDefectResponse>> HandleAsync(Guid moduleId, FormModuleDefectRequest request)
    {
        var error = FormModuleDefectRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(moduleId, request);
    }
}
