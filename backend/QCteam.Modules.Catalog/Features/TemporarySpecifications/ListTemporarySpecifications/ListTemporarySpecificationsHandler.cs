using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications.ListTemporarySpecifications;

public class ListTemporarySpecificationsHandler
{
    private readonly ITemporarySpecificationService _service;

    public ListTemporarySpecificationsHandler(ITemporarySpecificationService service) => _service = service;

    public Task<Result<List<TemporarySpecificationResponse>>> HandleAsync(Guid? productId, Guid? categoryId, bool includeEnded, CancellationToken ct)
        => _service.ListAsync(productId, categoryId, includeEnded, ct);
}
