using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Catalog.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Features.TemporarySpecifications;

public class TemporarySpecificationService : ITemporarySpecificationService
{
    private readonly IAppDbContext _db;

    public TemporarySpecificationService(IAppDbContext db) => _db = db;

    public async Task<Result<TemporarySpecificationResponse>> CreateAsync(TemporarySpecificationRequest request, CancellationToken ct)
    {
        await ExpireOverdueAsync(ct);

        var now = DateTime.UtcNow;
        var expiresAt = ToUtc(request.ExpiresAt);

        if (expiresAt <= now)
            return Error.Validation("expires_in_past", "Termin wygaśnięcia musi być w przyszłości.");

        var error = await CheckOwnerAsync(request, ct)
                    ?? await CheckSpecificationAsync(request, ct);
        if (error is not null)
            return error;

        // nowa tymczasowa norma dla tego samego celu zastępuje obowiązującą (stara zostaje jako historia)
        var replaced = await FindCurrentForSameTargetAsync(request, ct);
        foreach (var old in replaced)
        {
            old.EndedAt = now;
            old.EndedHow = SpecificationEndedHow.Replaced;
        }

        var temporary = new TemporarySpecification
        {
            SpecificationId = request.SpecificationId,
            SpecName = string.IsNullOrWhiteSpace(request.SpecName) ? null : request.SpecName.Trim(),
            ProductId = request.ProductId,
            CategoryId = request.CategoryId,
            Min = request.Min,
            Max = request.Max,
            Unit = request.Unit.Trim(),
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            ExpiresAt = expiresAt
        };

        _db.Set<TemporarySpecification>().Add(temporary);
        await _db.SaveChangesAsync(ct);

        return ToResponse(temporary);
    }

    public async Task<Result<TemporarySpecificationResponse>> GetAsync(Guid id, CancellationToken ct)
    {
        await ExpireOverdueAsync(ct);

        var temporary = await _db.Set<TemporarySpecification>().AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

        if (temporary is null)
            return Error.NotFound("temporary_specification_not_found", "Nie ma takiej tymczasowej normy.");

        return ToResponse(temporary);
    }

    public async Task<Result<List<TemporarySpecificationResponse>>> ListAsync(Guid? productId, Guid? categoryId, bool includeEnded, CancellationToken ct)
    {
        await ExpireOverdueAsync(ct);

        var query = _db.Set<TemporarySpecification>().AsNoTracking();

        // domyślnie tylko obowiązujące; zakończone (historia) na życzenie
        if (!includeEnded)
            query = query.Where(t => t.EndedAt == null);

        if (productId is not null)
            query = query.Where(t => t.ProductId == productId);

        if (categoryId is not null)
            query = query.Where(t => t.CategoryId == categoryId);

        var items = await query.OrderByDescending(t => t.CreatedAt).ToListAsync(ct);

        return items.Select(ToResponse).ToList();
    }

    public async Task<Result> EndAsync(Guid id, CancellationToken ct)
    {
        await ExpireOverdueAsync(ct);

        var temporary = await _db.Set<TemporarySpecification>().FirstOrDefaultAsync(t => t.Id == id, ct);

        if (temporary is null)
            return Error.NotFound("temporary_specification_not_found", "Nie ma takiej tymczasowej normy.");

        if (temporary.EndedAt is not null)
            return Error.Conflict("temporary_specification_already_ended", "Ta tymczasowa norma jest już zakończona.");

        temporary.EndedAt = DateTime.UtcNow;
        temporary.EndedHow = SpecificationEndedHow.Cleared;

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }

    public async Task ExpireOverdueAsync(CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var overdue = await _db.Set<TemporarySpecification>()
            .Where(t => t.EndedAt == null && t.ExpiresAt <= now)
            .ToListAsync(ct);

        if (overdue.Count == 0)
            return;

        foreach (var temporary in overdue)
        {
            // koniec wpisujemy jako zaplanowany termin, a nie jako chwilę, w której ktoś to zauważył
            temporary.EndedAt = temporary.ExpiresAt;
            temporary.EndedHow = SpecificationEndedHow.Expired;
        }

        await _db.SaveChangesAsync(ct);
    }

    // Właściciel (produkt albo kategoria) musi istnieć i być aktywny.
    private async Task<Error?> CheckOwnerAsync(TemporarySpecificationRequest request, CancellationToken ct)
    {
        if (request.ProductId is not null)
        {
            var product = await _db.Set<Product>().AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProductId, ct);

            if (product is null)
                return Error.Validation("product_not_found", "Wybrany produkt nie istnieje.");

            if (!product.IsActive)
                return Error.Validation("product_inactive", "Wybrany produkt jest nieaktywny.");
        }

        if (request.CategoryId is not null)
        {
            var category = await _db.Set<Category>().AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.CategoryId, ct);

            if (category is null)
                return Error.Validation("category_not_found", "Wybrana kategoria nie istnieje.");

            if (!category.IsActive)
                return Error.Validation("category_inactive", "Wybrana kategoria jest nieaktywna.");
        }

        return null;
    }

    // Jeśli wskazano istniejącą normę, musi istnieć i być aktywna.
    private async Task<Error?> CheckSpecificationAsync(TemporarySpecificationRequest request, CancellationToken ct)
    {
        if (request.SpecificationId is null)
            return null;

        var specification = await _db.Set<Specification>()
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SpecificationId, ct);

        if (specification is null)
            return Error.Validation("specification_not_found", "Wybrana norma nie istnieje.");

        if (!specification.IsActive)
            return Error.Validation("specification_inactive", "Wybrana norma jest nieaktywna.");

        return null;
    }

    // Obowiązujące tymczasowe normy tego samego właściciela i tego samego celu:
    // po SpecificationId, a gdy go nie ma, po nazwie (bez względu na wielkość liter).
    private async Task<List<TemporarySpecification>> FindCurrentForSameTargetAsync(TemporarySpecificationRequest request, CancellationToken ct)
    {
        var query = _db.Set<TemporarySpecification>()
            .Where(t => t.EndedAt == null
                        && t.ProductId == request.ProductId
                        && t.CategoryId == request.CategoryId);

        if (request.SpecificationId is not null)
            return await query.Where(t => t.SpecificationId == request.SpecificationId).ToListAsync(ct);

        var name = request.SpecName!.Trim().ToLower();

        return await query
            .Where(t => t.SpecificationId == null && t.SpecName != null && t.SpecName.ToLower() == name)
            .ToListAsync(ct);
    }

    // Npgsql przyjmuje do timestamptz tylko UTC, a Swagger może wysłać datę bez strefy.
    private static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    private static TemporarySpecificationResponse ToResponse(TemporarySpecification t) => new(
        t.Id, t.SpecificationId, t.SpecName, t.ProductId, t.CategoryId, t.Min, t.Max, t.Unit, t.Note,
        t.ExpiresAt, t.EndedAt, t.EndedHow, t.EndedAt is null, t.CreatedAt, t.UpdatedAt);
}
