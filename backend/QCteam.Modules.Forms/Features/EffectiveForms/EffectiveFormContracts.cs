using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormTemplates;

namespace QCteam.Modules.Forms.Features.EffectiveForms;

// Formularz złożony z warstw dla jednego typu inspekcji i (opcjonalnie) kategorii albo produktu: to widzi kontroler.
// TemplateIds to warstwy, z których go złożono, od góry (globalna, kategoria nadrzędna, kategoria, produkt).
// Tolerances to nadpisane tolerancje usterek; usterki bez wpisu mają tolerancję z katalogu.
public record EffectiveFormResponse(
    Guid InspectionTypeId,
    List<Guid> TemplateIds,
    List<FormTemplateModuleResponse> Modules,
    List<ToleranceOverride> Tolerances);
