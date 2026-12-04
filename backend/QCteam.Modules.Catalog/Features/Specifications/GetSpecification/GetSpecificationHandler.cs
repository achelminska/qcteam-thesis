using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications.GetSpecification;

public class GetSpecificationHandler
{
    private readonly ISpecificationService _service;

    public GetSpecificationHandler(ISpecificationService service) => _service = service;

    public Task<Result<SpecificationResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
