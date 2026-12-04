using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications.DeactivateSpecification;

public class DeactivateSpecificationHandler
{
    private readonly ISpecificationService _service;

    public DeactivateSpecificationHandler(ISpecificationService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.DeactivateAsync(id, ct);
}
