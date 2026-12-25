using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormFields.UpdateFormField;

public class UpdateFormFieldHandler
{
    private readonly IFormFieldService _service;

    public UpdateFormFieldHandler(IFormFieldService service) => _service = service;

    public async Task<Result<FormFieldResponse>> HandleAsync(Guid id, FormFieldRequest request)
    {
        var error = FormFieldRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.UpdateAsync(id, request);
    }
}
