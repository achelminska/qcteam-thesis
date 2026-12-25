using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.SaveInspection;

public class SaveInspectionHandler
{
    private readonly IInspectionService _service;

    public SaveInspectionHandler(IInspectionService service) => _service = service;

    public async Task<Result<InspectionResponse>> HandleAsync(Guid id, Guid userId, bool isHead, SaveInspectionRequest request)
    {
        var error = InspectionRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.SaveAsync(id, userId, isHead, request);
    }
}
