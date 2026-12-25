using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormModuleDefects;

public interface IFormModuleDefectService
{
    Task<Result<FormModuleDefectResponse>> CreateAsync(Guid moduleId, FormModuleDefectRequest request);
    Task<Result<FormModuleDefectResponse>> UpdateAsync(Guid id, FormModuleDefectRequest request);
    Task<Result> DeleteAsync(Guid id);
}
