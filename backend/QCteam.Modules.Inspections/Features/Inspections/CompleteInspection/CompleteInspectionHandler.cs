using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Features.Inspections.CompleteInspection;

public class CompleteInspectionHandler
{
    private readonly IInspectionService _service;

    public CompleteInspectionHandler(IInspectionService service) => _service = service;

    public async Task<Result<InspectionResponse>> HandleAsync(Guid id, Guid userId, bool isHead, CompleteInspectionRequest request)
    {
        var error = InspectionRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CompleteAsync(id, userId, isHead, request);
    }
}
