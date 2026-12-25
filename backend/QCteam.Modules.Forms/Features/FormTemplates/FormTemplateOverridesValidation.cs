using QCteam.Modules.Forms.Domain;
using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Features.FormTemplates;

// Sprawdzenia formatu Overrides, które nie wymagają bazy. Zwraca pierwszy błąd albo null.
internal static class FormTemplateOverridesValidation
{
    public static Error? Check(FormTemplateOverrides? overrides)
    {
        if (overrides?.Hidden is null || overrides.Fields is null || overrides.Tolerances is null)
            return Error.Validation("overrides_invalid", "Overrides need the hidden, fields and tolerances parts.");

        if (overrides.Hidden.Contains(Guid.Empty) || overrides.Fields.ContainsKey(Guid.Empty))
            return Error.Validation("override_element_invalid", "An override points to an empty element id.");

        foreach (var change in overrides.Fields.Values)
        {
            if (change is null)
                return Error.Validation("overrides_invalid", "An element override cannot be empty.");

            if (change.SortOrder < 0)
                return Error.Validation("sort_order_invalid", "Sort order cannot be negative.");

            if (change.SpecificationId is not null && !string.IsNullOrWhiteSpace(change.SpecName))
                return Error.Validation("specification_conflict", "Point to a specification either by id or by name, not both.");

            if (change.SpecName is { Length: > 200 })
                return Error.Validation("spec_name_too_long", "Specification name can be at most 200 characters long.");
        }

        foreach (var tolerance in overrides.Tolerances)
        {
            if (tolerance is null || tolerance.DefectTypeId == Guid.Empty)
                return Error.Validation("override_tolerance_invalid", "A tolerance override needs a defect type.");

            if (tolerance.Tolerance < 0)
                return Error.Validation("tolerance_invalid", "Tolerance cannot be negative.");
        }

        if (overrides.Tolerances.Select(t => t.DefectTypeId).Distinct().Count() != overrides.Tolerances.Count)
            return Error.Validation("override_tolerance_duplicate", "A defect type can have only one tolerance override.");

        return null;
    }
}
