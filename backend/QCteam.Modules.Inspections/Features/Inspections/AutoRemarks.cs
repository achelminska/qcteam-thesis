using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.EffectiveForms;

namespace QCteam.Modules.Inspections.Features.Inspections;

public record AutoRemark(Guid DefectTypeId, Guid FieldId);

// Usterki dodawane automatycznie, gdy średnia serii pomiarów wychodzi poza normę pola (Min, Max z migawki).
// Poniżej Min wchodzi usterka DefectBelowId, powyżej Max DefectAboveId; DefectMismatchId zastępuje którąś z nich, gdy
// ta nie jest ustawiona. Pole bez normy albo bez pomiarów niczego nie dodaje.
public static class AutoRemarks
{
    public static List<AutoRemark> Find(EffectiveFormResponse form, IReadOnlyDictionary<Guid, List<decimal>> measurementsByField)
    {
        var result = new List<AutoRemark>();

        foreach (var field in form.Modules.SelectMany(m => m.Fields))
        {
            if (field.Type != FieldType.Number || (field.Min is null && field.Max is null))
                continue;

            if (!measurementsByField.TryGetValue(field.Id, out var values) || values.Count == 0)
                continue;

            var average = values.Average();

            var defectTypeId =
                field.Min is not null && average < field.Min ? field.DefectBelowId ?? field.DefectMismatchId
                : field.Max is not null && average > field.Max ? field.DefectAboveId ?? field.DefectMismatchId
                : null;

            if (defectTypeId is not null)
                result.Add(new AutoRemark(defectTypeId.Value, field.Id));
        }

        return result;
    }
}
