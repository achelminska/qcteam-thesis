using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.InspectionTypes.CreateInspectionType;

public class CreateInspectionTypeHandler
{
    private readonly IInspectionTypeService _service;

    public CreateInspectionTypeHandler(IInspectionTypeService service) => _service = service;

    public async Task<Result<InspectionTypeResponse>> HandleAsync(InspectionTypeRequest request)
    {
        var error = InspectionTypeRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(request);
    }
}
