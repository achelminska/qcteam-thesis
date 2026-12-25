using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormFields.CreateFormField;

public class CreateFormFieldHandler
{
    private readonly IFormFieldService _service;

    public CreateFormFieldHandler(IFormFieldService service) => _service = service;

    public async Task<Result<FormFieldResponse>> HandleAsync(Guid moduleId, FormFieldRequest request)
    {
        var error = FormFieldRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(moduleId, request);
    }
}
