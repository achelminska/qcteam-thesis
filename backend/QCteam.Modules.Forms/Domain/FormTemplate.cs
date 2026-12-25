using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Domain;

// Szablon formularza dla jednego typu inspekcji w jednej warstwie. Na razie API tworzy tylko warstwę Global.
public class FormTemplate : BaseEntity
{
    public Guid InspectionTypeId { get; set; }

    public FormTemplateScope Scope { get; set; }

    // Category: wypełnione tylko CategoryId, Product: tylko ProductId, Global: oba puste (pilnuje CHECK w bazie)
    public Guid? CategoryId { get; set; }
    public Guid? ProductId { get; set; }
}
