using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications.ActivateSpecification;

public class ActivateSpecificationHandler
{
    private readonly ISpecificationService _service;

    public ActivateSpecificationHandler(ISpecificationService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.ActivateAsync(id, ct);
}
