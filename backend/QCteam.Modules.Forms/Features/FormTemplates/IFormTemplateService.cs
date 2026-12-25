using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates;

public interface IFormTemplateService
{
    Task<Result<FormTemplateSummary>> CreateAsync(FormTemplateRequest request);
    Task<Result<FormTemplateResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<FormTemplateSummary>>> ListAsync(Guid? inspectionTypeId, bool includeInactive, CancellationToken ct);
    Task<Result> DeactivateAsync(Guid id);
    Task<Result> ActivateAsync(Guid id);
}
