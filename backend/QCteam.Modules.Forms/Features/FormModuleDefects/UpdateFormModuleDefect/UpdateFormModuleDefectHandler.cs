using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModuleDefects.UpdateFormModuleDefect;

public class UpdateFormModuleDefectHandler
{
    private readonly IFormModuleDefectService _service;

    public UpdateFormModuleDefectHandler(IFormModuleDefectService service) => _service = service;

    public async Task<Result<FormModuleDefectResponse>> HandleAsync(Guid id, FormModuleDefectRequest request)
    {
        var error = FormModuleDefectRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.UpdateAsync(id, request);
    }
}
