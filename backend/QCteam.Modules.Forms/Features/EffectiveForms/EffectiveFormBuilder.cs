using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormModuleDefects;
using QCteam.Modules.Forms.Features.FormTemplates;

namespace QCteam.Modules.Forms.Features.EffectiveForms;

// Jedna warstwa razem z własnymi modułami, polami i grupami usterek.
public record FormLayer(
    FormTemplate Template,
    List<FormModule> Modules,
    List<FormField> Fields,
    List<FormModuleDefect> Defects);

// Składa formularz z warstw: bierze moduły, pola i grupy usterek wszystkich warstw, a potem stosuje Overrides.
// Warstwy podajemy od góry (globalna) do dołu (produkt); przy sprzecznych zmianach wygrywa warstwa niżej.
public static class EffectiveFormBuilder
{
    public static EffectiveFormResponse Build(Guid inspectionTypeId, IReadOnlyList<FormLayer> layers)
    {
        var hidden = new HashSet<Guid>();
        var changes = new Dictionary<Guid, FieldOverride>();
        var tolerances = new Dictionary<Guid, decimal>();

        foreach (var layer in layers)
        {
            var overrides = layer.Template.Overrides;

            hidden.UnionWith(overrides.Hidden);

            foreach (var (id, change) in overrides.Fields)
            {
                if (!changes.TryGetValue(id, out var merged))
                    changes[id] = merged = new FieldOverride();

                Merge(merged, change);
            }

            foreach (var tolerance in overrides.Tolerances)
                tolerances[tolerance.DefectTypeId] = tolerance.Tolerance;
        }

        var visible = layers
            .SelectMany(l => l.Modules.Select(m => (Module: m, Layer: l)))
            .Where(x => x.Module.IsActive && !hidden.Contains(x.Module.Id))
            .ToList();

        var modules = visible
            .Where(x => x.Module.ExtendsModuleId is null)
            .Select(x => ToModule(x.Module, x.Layer, hidden, changes))
            .ToDictionary(m => m.Id);

        // moduł rozszerzający dokłada swoje pola i grupy usterek do modułu z warstwy wyżej; gdy tamten jest ukryty, znika
        foreach (var (extension, layer) in visible.Where(x => x.Module.ExtendsModuleId is not null))
        {
            if (!modules.TryGetValue(extension.ExtendsModuleId!.Value, out var target))
                continue;

            var added = ToModule(extension, layer, hidden, changes);

            modules[target.Id] = target with
            {
                Fields = target.Fields.Concat(added.Fields).OrderBy(f => f.SortOrder).ThenBy(f => f.Label).ToList(),
                Defects = target.Defects.Concat(added.Defects).OrderBy(g => g.SortOrder).ToList()
            };
        }

        return new EffectiveFormResponse(
            inspectionTypeId,
            layers.Select(l => l.Template.Id).ToList(),
            modules.Values.OrderBy(m => m.SortOrder).ThenBy(m => m.Name).ToList(),
            tolerances.Select(t => new ToleranceOverride { DefectTypeId = t.Key, Tolerance = t.Value }).ToList());
    }

    private static FormTemplateModuleResponse ToModule(
        FormModule module, FormLayer layer, HashSet<Guid> hidden, Dictionary<Guid, FieldOverride> changes)
    {
        var fields = layer.Fields
            .Where(f => f.ModuleId == module.Id && f.IsActive && !hidden.Contains(f.Id))
            .Select(f => Apply(FormFieldService.ToResponse(f), changes.GetValueOrDefault(f.Id)))
            .OrderBy(f => f.SortOrder).ThenBy(f => f.Label)
            .ToList();

        var defects = layer.Defects
            .Where(g => g.ModuleId == module.Id && g.IsActive && !hidden.Contains(g.Id))
            .Select(g => FormModuleDefectService.ToResponse(g) with
            {
                SortOrder = changes.GetValueOrDefault(g.Id)?.SortOrder ?? g.SortOrder
            })
            .OrderBy(g => g.SortOrder)
            .ToList();

        return new FormTemplateModuleResponse(
            module.Id, module.Name, changes.GetValueOrDefault(module.Id)?.SortOrder ?? module.SortOrder, fields, defects);
    }

    private static FormFieldResponse Apply(FormFieldResponse field, FieldOverride? change)
    {
        if (change is null)
            return field;

        return field with
        {
            Required = change.Required ?? field.Required,
            AllowPhotos = change.AllowPhotos ?? field.AllowPhotos,
            SortOrder = change.SortOrder ?? field.SortOrder,
            // norma wskazana po id i po nazwie wykluczają się, więc zmiana jednego sposobu kasuje drugi
            SpecificationId = change.SpecificationId ?? (HasSpecName(change) ? null : field.SpecificationId),
            SpecName = HasSpecName(change) ? change.SpecName!.Trim() : (change.SpecificationId is not null ? null : field.SpecName),
            DefectBelowId = change.DefectBelowId ?? field.DefectBelowId,
            DefectAboveId = change.DefectAboveId ?? field.DefectAboveId,
            DefectMismatchId = change.DefectMismatchId ?? field.DefectMismatchId
        };
    }

    // Dokłada zmiany warstwy niżej do już zebranych; tylko ustawione wartości nadpisują.
    private static void Merge(FieldOverride target, FieldOverride change)
    {
        target.Required = change.Required ?? target.Required;
        target.AllowPhotos = change.AllowPhotos ?? target.AllowPhotos;
        target.SortOrder = change.SortOrder ?? target.SortOrder;
        target.DefectBelowId = change.DefectBelowId ?? target.DefectBelowId;
        target.DefectAboveId = change.DefectAboveId ?? target.DefectAboveId;
        target.DefectMismatchId = change.DefectMismatchId ?? target.DefectMismatchId;

        if (change.SpecificationId is not null)
        {
            target.SpecificationId = change.SpecificationId;
            target.SpecName = null;
        }
        else if (HasSpecName(change))
        {
            target.SpecName = change.SpecName;
            target.SpecificationId = null;
        }
    }

    private static bool HasSpecName(FieldOverride change) => !string.IsNullOrWhiteSpace(change.SpecName);
}
