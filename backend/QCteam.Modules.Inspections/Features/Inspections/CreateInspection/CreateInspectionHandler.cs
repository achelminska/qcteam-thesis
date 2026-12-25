using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.CreateInspection;

public class CreateInspectionHandler
{
    private readonly IInspectionService _service;

    public CreateInspectionHandler(IInspectionService service) => _service = service;

    public async Task<Result<InspectionResponse>> HandleAsync(Guid userId, CreateInspectionRequest request)
    {
        var error = InspectionRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(userId, request);
    }
}
