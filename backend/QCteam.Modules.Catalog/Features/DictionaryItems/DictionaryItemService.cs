using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.DictionaryItems;

public class DictionaryItemService : IDictionaryItemService
{
    private readonly IAppDbContext _db;

    public DictionaryItemService(IAppDbContext db) => _db = db;

    public async Task<Result<DictionaryItemResponse>> CreateAsync(Guid dictionaryId, DictionaryItemRequest request, CancellationToken ct)
    {
        var dictionary = await _db.Set<Dictionary>().AsNoTracking().FirstOrDefaultAsync(d => d.Id == dictionaryId, ct);

        if (dictionary is null)
            return Error.NotFound("dictionary_not_found", "Nie ma takiego słownika.");

        if (!dictionary.IsActive)
            return Error.Conflict("dictionary_inactive", "Nie można dodawać pozycji do nieaktywnego słownika.");

        var item = new DictionaryItem
        {
            DictionaryId = dictionaryId,
            Value = request.Value.Trim(),
            SortOrder = request.SortOrder
        };

        _db.Set<DictionaryItem>().Add(item);
        await _db.SaveChangesAsync(ct);

        return ToResponse(item);
    }

    public async Task<Result<List<DictionaryItemResponse>>> ListAsync(Guid dictionaryId, bool includeInactive, CancellationToken ct)
    {
        if (!await _db.Set<Dictionary>().AnyAsync(d => d.Id == dictionaryId, ct))
            return Error.NotFound("dictionary_not_found", "Nie ma takiego słownika.");

        var query = _db.Set<DictionaryItem>().AsNoTracking().Where(i => i.DictionaryId == dictionaryId);

        // domyślnie tylko aktywne pozycje (lista wyboru); nieaktywne na życzenie
        if (!includeInactive)
            query = query.Where(i => i.IsActive);

        var items = await query.OrderBy(i => i.SortOrder).ThenBy(i => i.Value).ToListAsync(ct);

        return items.Select(ToResponse).ToList();
    }

    public async Task<Result<DictionaryItemResponse>> UpdateAsync(Guid dictionaryId, Guid itemId, DictionaryItemRequest request, CancellationToken ct)
    {
        var item = await FindAsync(dictionaryId, itemId, ct);

        if (item is null)
            return Error.NotFound("dictionary_item_not_found", "Nie ma takiej pozycji słownika.");

        item.Value = request.Value.Trim();
        item.SortOrder = request.SortOrder;

        await _db.SaveChangesAsync(ct);

        return ToResponse(item);
    }

    public Task<Result> DeactivateAsync(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => SetActiveAsync(dictionaryId, itemId, false, ct);

    public Task<Result> ActivateAsync(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => SetActiveAsync(dictionaryId, itemId, true, ct);

    private async Task<Result> SetActiveAsync(Guid dictionaryId, Guid itemId, bool isActive, CancellationToken ct)
    {
        var item = await FindAsync(dictionaryId, itemId, ct);

        if (item is null)
            return Error.NotFound("dictionary_item_not_found", "Nie ma takiej pozycji słownika.");

        // pozycja nie może być aktywna w nieaktywnym słowniku
        if (isActive)
        {
            var dictionaryActive = await _db.Set<Dictionary>().AnyAsync(d => d.Id == dictionaryId && d.IsActive, ct);

            if (!dictionaryActive)
                return Error.Conflict("dictionary_inactive", "Nie można aktywować pozycji nieaktywnego słownika.");
        }

        item.IsActive = isActive;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    // Pozycja musi należeć do wskazanego słownika (inaczej trafiłaby z innej ścieżki).
    private Task<DictionaryItem?> FindAsync(Guid dictionaryId, Guid itemId, CancellationToken ct)
        => _db.Set<DictionaryItem>()
            .FirstOrDefaultAsync(i => i.Id == itemId && i.DictionaryId == dictionaryId, ct);

    private static DictionaryItemResponse ToResponse(DictionaryItem i) => new(
        i.Id, i.DictionaryId, i.Value, i.SortOrder, i.IsActive, i.CreatedAt, i.UpdatedAt, i.DeletedAt);
}
