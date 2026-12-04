using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Specifications.ListSpecifications;

public class ListSpecificationsHandler
{
    private readonly ISpecificationService _service;

    public ListSpecificationsHandler(ISpecificationService service) => _service = service;

    public Task<Result<List<SpecificationResponse>>> HandleAsync(Guid? productId, Guid? categoryId, bool includeInactive, CancellationToken ct)
        => _service.ListAsync(productId, categoryId, includeInactive, ct);
}
