using Microsoft.EntityFrameworkCore;
using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.Common;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates;

// Sprawdzenia Overrides, które wymagają bazy: elementy muszą istnieć w warstwach wyżej, a zmienione wartości
// muszą spełniać te same reguły co zwykłe pole i pasować do warstwy.
internal static class FormTemplateOverridesCheck
{
    private enum ElementKind { Module, Field, DefectGroup }

    private record Element(ElementKind Kind, FieldType? FieldType);

    public static async Task<Error?> CheckAsync(IAppDbContext db, FormTemplate template, FormTemplateOverrides overrides)
    {
        var context = new ModuleContext(template.Id, template.Scope, template.CategoryId, template.ProductId);

        var elements = await FindElementsAsync(db, context, template.InspectionTypeId, overrides);

        foreach (var id in overrides.Hidden.Concat(overrides.Fields.Keys))
        {
            if (!elements.ContainsKey(id))
                return Error.Validation("override_target_not_found", "An override points to an element that does not exist in the layers above this one.");
        }

        foreach (var (id, change) in overrides.Fields)
        {
            var element = elements[id];

            var error = element.Kind == ElementKind.Field
                ? await CheckFieldChangeAsync(db, change, element.FieldType!.Value, context)
                : CheckOrderOnly(change);

            if (error is not null)
                return error;
        }

        foreach (var tolerance in overrides.Tolerances)
        {
            var error = await DefectTypeReference.CheckAsync(db, tolerance.DefectTypeId, context);
            if (error is not null)
                return error;
        }

        return null;
    }

    // Moduły, pola i grupy usterek z warstw wyżej, o które pyta Overrides.
    private static async Task<Dictionary<Guid, Element>> FindElementsAsync(
        IAppDbContext db, ModuleContext context, Guid inspectionTypeId, FormTemplateOverrides overrides)
    {
        var referenced = overrides.Hidden.Concat(overrides.Fields.Keys).Distinct().ToList();
        var templateIds = await db.AncestorTemplateIdsAsync(context, inspectionTypeId);

        var layerModules = db.Set<FormModule>().Where(m => templateIds.Contains(m.TemplateId));
        var layerModuleIds = layerModules.Select(m => m.Id);

        var modules = await layerModules.Where(m => referenced.Contains(m.Id)).Select(m => m.Id).ToListAsync();

        var fields = await db.Set<FormField>()
            .Where(f => referenced.Contains(f.Id) && layerModuleIds.Contains(f.ModuleId))
            .Select(f => new { f.Id, f.Type })
            .ToListAsync();

        var groups = await db.Set<FormModuleDefect>()
            .Where(g => referenced.Contains(g.Id) && layerModuleIds.Contains(g.ModuleId))
            .Select(g => g.Id)
            .ToListAsync();

        var elements = new Dictionary<Guid, Element>();

        foreach (var id in modules)
            elements[id] = new Element(ElementKind.Module, null);

        foreach (var field in fields)
            elements[field.Id] = new Element(ElementKind.Field, field.Type);

        foreach (var id in groups)
            elements[id] = new Element(ElementKind.DefectGroup, null);

        return elements;
    }

    // Moduł i grupa usterek mają tylko kolejność.
    private static Error? CheckOrderOnly(FieldOverride change)
    {
        var onlyOrder = change.Required is null && change.AllowPhotos is null && change.SpecificationId is null
                        && string.IsNullOrWhiteSpace(change.SpecName) && change.DefectBelowId is null
                        && change.DefectAboveId is null && change.DefectMismatchId is null;

        return onlyOrder
            ? null
            : Error.Validation("override_order_only", "A module or defect group override can only change the sort order.");
    }

    // Te same reguły co przy zwykłym polu (FormFieldRequestValidation), ale dla zmienionych wartości.
    private static async Task<Error?> CheckFieldChangeAsync(IAppDbContext db, FieldOverride change, FieldType type, ModuleContext context)
    {
        if (change.Required == true && type == FieldType.ProductInfo)
            return Error.Validation("product_info_not_required", "The product info block has no answer, so it cannot be required.");

        if (change.AllowPhotos == true && type.IsSystem())
            return Error.Validation("system_field_photos_not_allowed", "A system block cannot have photos; add a Photos block instead.");

        if ((change.SpecificationId is not null || !string.IsNullOrWhiteSpace(change.SpecName)) && type != FieldType.Number)
            return Error.Validation("specification_number_only", "Only a Number field can point to a specification.");

        if ((change.DefectBelowId is not null || change.DefectAboveId is not null) && type != FieldType.Number)
            return Error.Validation("defect_thresholds_number_only", "Only a Number field can have defects for values below the minimum or above the maximum.");

        if (change.DefectMismatchId is not null && type != FieldType.List)
            return Error.Validation("defect_mismatch_list_only", "Only a List field can have a defect for a value that does not match the norm.");

        return await SpecificationReference.CheckAsync(db, change.SpecificationId, change.SpecName, context)
               ?? await DefectTypeReference.CheckAsync(db, change.DefectBelowId, context)
               ?? await DefectTypeReference.CheckAsync(db, change.DefectAboveId, context)
               ?? await DefectTypeReference.CheckAsync(db, change.DefectMismatchId, context);
    }
}
