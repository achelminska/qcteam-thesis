using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates.GetFormTemplate;

public class GetFormTemplateHandler
{
    private readonly IFormTemplateService _service;

    public GetFormTemplateHandler(IFormTemplateService service) => _service = service;

    public Task<Result<FormTemplateResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
