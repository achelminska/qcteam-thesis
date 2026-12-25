using QCteam.SharedKernel;

namespace QCteam.Modules.Inspections.Domain;

// Odpowiedź na jedno pole formularza. FieldId wskazuje pole z migawki, nie jest kluczem obcym.
public class InspectionAnswer : BaseEntity
{
    public Guid InspectionId { get; set; }

    public Guid FieldId { get; set; }

    public string? ValueText { get; set; }
}
