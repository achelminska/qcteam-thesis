using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.SharedKernel;
using CatalogSpecification = QCteam.Modules.Catalog.Domain.Specification;
using CatalogTemporarySpecification = QCteam.Modules.Catalog.Domain.TemporarySpecification;

namespace QCteam.Modules.Forms.Features.EffectiveForms;

// Pole pomiarowe w formularzu wskazuje normę po id albo po nazwie. Dla konkretnego produktu wybieramy norm tej nazwy:
// tymczasowa zmiana normy (produktu, potem kategorii), a gdy jej nie ma, norma produktu, potem najbliższej kategorii.
internal static class SpecificationResolver
{
    public static async Task<EffectiveFormResponse> ApplyAsync(
        IAppDbContext db, EffectiveFormResponse form, Guid productId, List<Guid> chain, CancellationToken ct)
    {
        var linked = form.Modules
            .SelectMany(m => m.Fields)
            .Where(f => f.Type == FieldType.Number && (f.SpecificationId is not null || f.SpecName is not null))
            .ToList();

        if (linked.Count == 0)
            return form;

        var now = DateTime.UtcNow;

        var specs = await db.Set<CatalogSpecification>().AsNoTracking()
            .Where(s => s.ProductId == productId || (s.CategoryId != null && chain.Contains(s.CategoryId.Value)))
            .ToListAsync(ct);

        // pole może wskazywać normę spoza tego produktu i jego kategorii (np. po zmianie kategorii)
        var knownIds = specs.Select(s => s.Id).ToList();
        var missingIds = linked
            .Where(f => f.SpecificationId is not null && !knownIds.Contains(f.SpecificationId.Value))
            .Select(f => f.SpecificationId!.Value)
            .Distinct()
            .ToList();

        var referenced = missingIds.Count == 0
            ? new List<CatalogSpecification>()
            : await db.Set<CatalogSpecification>().AsNoTracking().Where(s => missingIds.Contains(s.Id)).ToListAsync(ct);

        var all = specs.Concat(referenced).ToList();

        var temporaries = await db.Set<CatalogTemporarySpecification>().AsNoTracking()
            .Where(t => t.EndedAt == null && t.ExpiresAt > now
                        && (t.ProductId == productId || (t.CategoryId != null && chain.Contains(t.CategoryId.Value))))
            .ToListAsync(ct);

        // norma produktu wygrywa z normą kategorii, a spośród kategorii wygrywa najbliższa (łańcuch jest od góry)
        int Rank(Guid? specProductId, Guid? specCategoryId) =>
            specProductId is not null ? 1000 : specCategoryId is null ? 0 : 1 + chain.IndexOf(specCategoryId.Value);

        static bool SameName(string? a, string? b) =>
            a is not null && b is not null && string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

        FormFieldResponse Resolve(FormFieldResponse field)
        {
            if (field.Type != FieldType.Number || (field.SpecificationId is null && field.SpecName is null))
                return field;

            var referencedSpec = field.SpecificationId is null ? null : all.FirstOrDefault(s => s.Id == field.SpecificationId);
            var name = (referencedSpec?.Name ?? field.SpecName)?.Trim();

            if (string.IsNullOrEmpty(name))
                return field;

            var sameName = all.Where(s => SameName(s.Name, name)).ToList();
            var baseSpec = sameName.OrderByDescending(s => Rank(s.ProductId, s.CategoryId)).FirstOrDefault() ?? referencedSpec;

            var specIds = sameName.Select(s => s.Id).ToHashSet();

            if (referencedSpec is not null)
                specIds.Add(referencedSpec.Id);

            var temporary = temporaries
                .Where(t => (t.SpecificationId is not null && specIds.Contains(t.SpecificationId.Value)) || SameName(t.SpecName, name))
                .OrderByDescending(t => Rank(t.ProductId, t.CategoryId))
                .ThenByDescending(t => t.CreatedAt)
                .FirstOrDefault();

            if (temporary is not null)
            {
                return field with
                {
                    SpecName = name,
                    Min = temporary.Min,
                    Max = temporary.Max,
                    SpecUnit = string.IsNullOrEmpty(temporary.Unit) ? baseSpec?.Unit : temporary.Unit
                };
            }

            if (baseSpec is null)
                return field;

            return field with { SpecName = name, Min = baseSpec.Min, Max = baseSpec.Max, SpecUnit = baseSpec.Unit };
        }

        var modules = form.Modules
            .Select(m => m with { Fields = m.Fields.Select(Resolve).ToList() })
            .ToList();

        return form with { Modules = modules };
    }
}
