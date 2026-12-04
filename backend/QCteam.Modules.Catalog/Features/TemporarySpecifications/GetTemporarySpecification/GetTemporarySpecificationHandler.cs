using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.GetTemporarySpecification;

public class GetTemporarySpecificationHandler
{
    private readonly ITemporarySpecificationService _service;

    public GetTemporarySpecificationHandler(ITemporarySpecificationService service) => _service = service;

    public Task<Result<TemporarySpecificationResponse>> HandleAsync(Guid id, CancellationToken ct)
        => _service.GetAsync(id, ct);
}
