using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormTemplates;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeFormTemplateService : IFormTemplateService
{
    public bool Called { get; private set; }

    public Task<Result<FormTemplateSummary>> CreateAsync(FormTemplateRequest request)
    {
        Called = true;
        return Task.FromResult<Result<FormTemplateSummary>>(new FormTemplateSummary(
            Guid.NewGuid(), request.InspectionTypeId, request.Scope, request.CategoryId, request.ProductId,
            null, null, true, DateTime.UtcNow, DateTime.UtcNow));
    }

    public Task<Result<FormTemplateOverrides>> SetOverridesAsync(Guid id, FormTemplateOverrides overrides)
    {
        Called = true;
        return Task.FromResult<Result<FormTemplateOverrides>>(overrides);
    }

    public Task<Result<FormTemplateResponse>> GetAsync(Guid id, CancellationToken ct) => throw new NotImplementedException();
    public Task<Result<List<FormTemplateSummary>>> ListAsync(Guid? inspectionTypeId, bool includeInactive, CancellationToken ct) => throw new NotImplementedException();
    public Task<Result> DeactivateAsync(Guid id) => throw new NotImplementedException();
    public Task<Result> ActivateAsync(Guid id) => throw new NotImplementedException();
}
