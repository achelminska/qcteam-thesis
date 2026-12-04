using QCteam.Modules.Catalog.Features.Suppliers;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeSupplierService : ISupplierService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<SupplierResponse>> CreateAsync(SupplierRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<SupplierResponse>>(ToResponse(request));
    }

    public Task<Result<SupplierResponse>> UpdateAsync(Guid id, SupplierRequest request, CancellationToken ct)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<SupplierResponse>>(ToResponse(request));
    }

    public Task<Result<SupplierResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<SupplierResponse>>> ListAsync(string? search, bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    private static SupplierResponse ToResponse(SupplierRequest r) => new(
        Guid.NewGuid(), r.Name, r.ContactPerson, r.Email, r.Phone, r.Address,
        true, DateTime.UtcNow, DateTime.UtcNow, null);
}