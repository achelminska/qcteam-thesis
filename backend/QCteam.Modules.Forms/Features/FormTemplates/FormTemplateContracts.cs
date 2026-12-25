using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormModuleDefects;

namespace QCteam.Modules.Forms.Features.FormTemplates;

// Na razie tworzymy tylko szablon globalny, więc wystarczy typ inspekcji.
public record FormTemplateRequest(Guid InspectionTypeId);

public record FormTemplateSummary(
    Guid Id,
    Guid InspectionTypeId,
    FormTemplateScope Scope,
    Guid? CategoryId,
    Guid? ProductId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);

// Moduł razem z polami, do pokazania całego szablonu naraz.
public record FormTemplateModuleResponse(
    Guid Id,
    string Name,
    int SortOrder,
    List<FormFieldResponse> Fields,
    List<FormModuleDefectResponse> Defects);

public record FormTemplateResponse(
    Guid Id,
    Guid InspectionTypeId,
    FormTemplateScope Scope,
    Guid? CategoryId,
    Guid? ProductId,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<FormTemplateModuleResponse> Modules);
