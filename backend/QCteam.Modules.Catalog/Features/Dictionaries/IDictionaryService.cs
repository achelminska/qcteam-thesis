using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries;

public interface IDictionaryService
{
    Task<Result<DictionaryResponse>> CreateAsync(DictionaryRequest request);
    Task<Result<DictionaryResponse>> GetAsync(Guid id, CancellationToken ct);
    Task<Result<List<DictionaryResponse>>> ListAsync(bool includeInactive, CancellationToken ct);
    Task<Result<DictionaryResponse>> UpdateAsync(Guid id, DictionaryRequest request);
    Task<Result> DeactivateAsync(Guid id);
    Task<Result> ActivateAsync(Guid id);
}
