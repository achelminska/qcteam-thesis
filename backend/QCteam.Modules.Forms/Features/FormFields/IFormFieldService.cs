using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormFields;

public interface IFormFieldService
{
    Task<Result<FormFieldResponse>> CreateAsync(Guid moduleId, FormFieldRequest request);
    Task<Result<FormFieldResponse>> UpdateAsync(Guid id, FormFieldRequest request);
    Task<Result> DeleteAsync(Guid id);
}
