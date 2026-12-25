using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates.ListFormTemplates;

public class ListFormTemplatesHandler
{
    private readonly IFormTemplateService _service;

    public ListFormTemplatesHandler(IFormTemplateService service) => _service = service;

    public Task<Result<List<FormTemplateSummary>>> HandleAsync(Guid? inspectionTypeId, bool includeInactive, CancellationToken ct)
        => _service.ListAsync(inspectionTypeId, includeInactive, ct);
}
