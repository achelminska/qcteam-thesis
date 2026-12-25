using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormFields.DeleteFormField;

public class DeleteFormFieldHandler
{
    private readonly IFormFieldService _service;

    public DeleteFormFieldHandler(IFormFieldService service) => _service = service;

    public Task<Result> HandleAsync(Guid id) => _service.DeleteAsync(id);
}
