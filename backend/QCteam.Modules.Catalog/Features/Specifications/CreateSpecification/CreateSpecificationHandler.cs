using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications.CreateSpecification;

public class CreateSpecificationHandler
{
    private readonly ISpecificationService _service;

    public CreateSpecificationHandler(ISpecificationService service) => _service = service;

    public async Task<Result<SpecificationResponse>> HandleAsync(SpecificationRequest request, CancellationToken ct)
    {
        var error = SpecificationRequestValidation.Check(request);
        if (error is not null)
            return error;

        return await _service.CreateAsync(request, ct);
    }
}
