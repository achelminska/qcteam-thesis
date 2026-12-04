using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.EndTemporarySpecification;

public class EndTemporarySpecificationHandler
{
    private readonly ITemporarySpecificationService _service;

    public EndTemporarySpecificationHandler(ITemporarySpecificationService service) => _service = service;

    public Task<Result> HandleAsync(Guid id, CancellationToken ct)
        => _service.EndAsync(id, ct);
}
