using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates.CreateFormTemplate;

public class CreateFormTemplateHandler
{
    private readonly IFormTemplateService _service;

    public CreateFormTemplateHandler(IFormTemplateService service) => _service = service;

    public async Task<Result<FormTemplateSummary>> HandleAsync(FormTemplateRequest request)
    {
        if (request.InspectionTypeId == Guid.Empty)
            return Error.Validation("inspection_type_required", "Inspection type is required.");

        return await _service.CreateAsync(request);
    }
}
