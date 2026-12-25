using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.InspectionTypes.UpdateInspectionType;

public class UpdateInspectionTypeHandler
{
    private readonly IInspectionTypeService _service;

    public UpdateInspectionTypeHandler(IInspectionTypeService service) => _service = service;

    public async Task<Result<InspectionTypeResponse>> HandleAsync(Guid id, InspectionTypeRequest request)
    {
        var error = InspectionTypeRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.UpdateAsync(id, request);
    }
}
