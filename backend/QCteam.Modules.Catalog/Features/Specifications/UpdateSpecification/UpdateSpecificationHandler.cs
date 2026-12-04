using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications.UpdateSpecification;

public class UpdateSpecificationHandler
{
    private readonly ISpecificationService _service;

    public UpdateSpecificationHandler(ISpecificationService service) => _service = service;

    public async Task<Result<SpecificationResponse>> HandleAsync(Guid id, SpecificationRequest request, CancellationToken ct)
    {
        var error = SpecificationRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.UpdateAsync(id, request, ct);
    }
}
