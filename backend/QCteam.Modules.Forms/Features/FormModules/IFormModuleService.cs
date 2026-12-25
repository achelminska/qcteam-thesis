using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModules;

public interface IFormModuleService
{
    Task<Result<FormModuleResponse>> CreateAsync(Guid templateId, FormModuleRequest request);
    Task<Result<FormModuleResponse>> UpdateAsync(Guid id, FormModuleRequest request);
    Task<Result> DeleteAsync(Guid id);
}
