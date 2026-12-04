using QCteam.Modules.Catalog.Features.Dictionaries;
using QCteam.SharedKernel;

namespace Tests.Unit;

public class FakeDictionaryService : IDictionaryService
{
    public bool CreateCalled { get; private set; }
    public bool UpdateCalled { get; private set; }

    public Task<Result<DictionaryResponse>> CreateAsync(DictionaryRequest request, CancellationToken ct)
    {
        CreateCalled = true;
        return Task.FromResult<Result<DictionaryResponse>>(ToResponse(request));
    }

    public Task<Result<DictionaryResponse>> UpdateAsync(Guid id, DictionaryRequest request, CancellationToken ct)
    {
        UpdateCalled = true;
        return Task.FromResult<Result<DictionaryResponse>>(ToResponse(request));
    }

    public Task<Result<DictionaryResponse>> GetAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result<List<DictionaryResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> DeactivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    public Task<Result> ActivateAsync(Guid id, CancellationToken ct)
        => throw new NotImplementedException();

    private static DictionaryResponse ToResponse(DictionaryRequest r) => new(
        Guid.NewGuid(), r.Name, true, DateTime.UtcNow, DateTime.UtcNow, null);
}
