using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates.SetFormTemplateOverrides;

public class SetFormTemplateOverridesHandler
{
    private readonly IFormTemplateService _service;

    public SetFormTemplateOverridesHandler(IFormTemplateService service) => _service = service;

    public async Task<Result<FormTemplateOverrides>> HandleAsync(Guid id, FormTemplateOverrides overrides)
    {
        var error = FormTemplateOverridesValidation.Check(overrides);
        if (error is not null)
            return error;

        return await _service.SetOverridesAsync(id, overrides);
    }
}
