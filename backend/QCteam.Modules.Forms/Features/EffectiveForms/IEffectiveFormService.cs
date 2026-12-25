using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.EffectiveForms;

public interface IEffectiveFormService
{
    Task<Result<EffectiveFormResponse>> GetAsync(Guid inspectionTypeId, Guid? categoryId, Guid? productId, CancellationToken ct);
}
