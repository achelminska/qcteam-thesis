using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormModuleDefects;

namespace QCteam.Modules.Forms.Features.FormTemplates;

// Warstwa i jej cel: Global bez celu, Category z CategoryId, Product z ProductId.
public record FormTemplateRequest(
    Guid InspectionTypeId,
    FormTemplateScope Scope = FormTemplateScope.Global,
    Guid? CategoryId = null,
    Guid? ProductId = null);

public record FormTemplateSummary(
    Guid Id,
    Guid InspectionTypeId,
    FormTemplateScope Scope,
    Guid? CategoryId,
    Guid? ProductId,
    Guid? CopiedFromTemplateId,
    DateTime? CopiedAt,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);

// Moduł razem z polami, do pokazania całego szablonu naraz.
public record FormTemplateModuleResponse(
    Guid Id,
    string Name,
    int SortOrder,
    List<FormFieldResponse> Fields,
    List<FormModuleDefectResponse> Defects,
    Guid? ExtendsModuleId = null);

public record FormTemplateResponse(
    Guid Id,
    Guid InspectionTypeId,
    FormTemplateScope Scope,
    Guid? CategoryId,
    Guid? ProductId,
    Guid? CopiedFromTemplateId,
    DateTime? CopiedAt,
    FormTemplateOverrides Overrides,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<FormTemplateModuleResponse> Modules);
