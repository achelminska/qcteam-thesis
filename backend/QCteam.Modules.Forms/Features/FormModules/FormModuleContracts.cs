namespace QCteam.Modules.Forms.Features.FormModules;

public record FormModuleRequest(
    string Name,
    int SortOrder,
    // Tylko przy tworzeniu w warstwie kategorii albo produktu: id modułu z warstwy wyżej, do którego moduł dokłada pola.
    // Wtedy nazwa i kolejność pochodzą z modułu rozszerzanego.
    Guid? ExtendsModuleId = null);

public record FormModuleResponse(
    Guid Id,
    Guid TemplateId,
    string Name,
    int SortOrder,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    Guid? ExtendsModuleId = null);
