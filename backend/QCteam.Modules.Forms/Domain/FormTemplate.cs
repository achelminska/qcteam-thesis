using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Domain;

// Szablon formularza dla jednego typu inspekcji w jednej warstwie (Global, Category albo Product).
public class FormTemplate : BaseEntity
{
    public Guid InspectionTypeId { get; set; }

    public FormTemplateScope Scope { get; set; }

    // Category: wypełnione tylko CategoryId, Product: tylko ProductId, Global: oba puste (pilnuje CHECK w bazie)
    public Guid? CategoryId { get; set; }
    public Guid? ProductId { get; set; }

    // zmiany względem warstw wyżej (jsonb)
    public FormTemplateOverrides Overrides { get; set; } = new();

    // z którego szablonu skopiowano ten i kiedy (oba wypełnione albo oba puste)
    public Guid? CopiedFromTemplateId { get; set; }
    public DateTime? CopiedAt { get; set; }
}
