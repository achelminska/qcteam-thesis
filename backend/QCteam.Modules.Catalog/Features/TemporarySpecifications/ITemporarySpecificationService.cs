using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications;

public interface ITemporarySpecificationService
{
    Task<Result<TemporarySpecificationResponse>> CreateAsync(TemporarySpecificationRequest request, CancellationToken ct);
    Task<Result<TemporarySpecificationResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<TemporarySpecificationResponse>>> ListAsync(Guid? productId, Guid? categoryId, bool includeEnded, CancellationToken ct);
    Task<Result> EndAsync(Guid id, CancellationToken ct);

    // Oznacza jako zakończone (Expired) wszystkie normy, którym minął termin. Wołana przy każdym odczycie,
    // dlatego może z niej korzystać też profil produktu, gdy powstanie.
    Task ExpireOverdueAsync(CancellationToken ct);
}
