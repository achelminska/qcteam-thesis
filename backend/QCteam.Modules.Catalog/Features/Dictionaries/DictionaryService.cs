using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.Dictionaries;

public class DictionaryService : IDictionaryService
{
    private readonly IAppDbContext _db;

    public DictionaryService(IAppDbContext db) => _db = db;

    public async Task<Result<DictionaryResponse>> CreateAsync(DictionaryRequest request)
    {
        var dictionary = new Dictionary { Name = request.Name.Trim() };

        _db.Set<Dictionary>().Add(dictionary);
        await _db.SaveChangesAsync();

        return ToResponse(dictionary);
    }

    public async Task<Result<DictionaryResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        var dictionary = await _db.Set<Dictionary>().FirstOrDefaultAsync(d => d.Id == id, ct);

        if (dictionary is null)
            return Error.NotFound("dictionary_not_found", "Nie ma takiego słownika.");

        return ToResponse(dictionary);
    }

    public async Task<Result<List<DictionaryResponse>>> ListAsync(bool includeInactive, CancellationToken ct)
    {
        var query = _db.Set<Dictionary>().AsNoTracking();

        // domyślnie tylko aktywne; nieaktywne (dezaktywowane) są widoczne na życzenie
        if (!includeInactive)
            query = query.Where(d => d.IsActive);

        var dictionaries = await query.OrderBy(d => d.Name).ToListAsync(ct);

        return dictionaries.Select(ToResponse).ToList();
    }

    public async Task<Result<DictionaryResponse>> UpdateAsync(Guid id, DictionaryRequest request)
    {
        var dictionary = await _db.Set<Dictionary>().FirstOrDefaultAsync(d => d.Id == id);

        if (dictionary is null)
            return Error.NotFound("dictionary_not_found", "Nie ma takiego słownika.");

        dictionary.Name = request.Name.Trim();

        await _db.SaveChangesAsync();

        return ToResponse(dictionary);
    }

    public Task<Result> DeactivateAsync(Guid id)
        => SetActiveAsync(id, false);

    public Task<Result> ActivateAsync(Guid id)
        => SetActiveAsync(id, true);

    // Dezaktywacja zamiast usuwania: słownik zostaje w bazie, bo formularze i raporty mogą go używać.
    private async Task<Result> SetActiveAsync(Guid id, bool isActive)
    {
        var dictionary = await _db.Set<Dictionary>().FirstOrDefaultAsync(d => d.Id == id);

        if (dictionary is null)
            return Error.NotFound("dictionary_not_found", "Nie ma takiego słownika.");

        dictionary.IsActive = isActive;

        await _db.SaveChangesAsync();

        return Result.Success();
    }

    private static DictionaryResponse ToResponse(Dictionary d) => new(
        d.Id, d.Name, d.IsActive, d.CreatedAt, d.UpdatedAt, d.DeletedAt);
}
