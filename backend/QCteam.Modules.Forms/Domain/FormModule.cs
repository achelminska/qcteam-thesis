using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Domain;

// Sekcja formularza, która grupuje pola.
public class FormModule : BaseEntity
{
    public Guid TemplateId { get; set; }

    public string Name { get; set; } = "";

    public int SortOrder { get; set; }

    // Moduł warstwy, który dokłada pola i grupy usterek do modułu z warstwy wyżej (zamiast być osobną sekcją).
    // Nazwa i kolejność liczą się wtedy z modułu rozszerzanego.
    public Guid? ExtendsModuleId { get; set; }
}
