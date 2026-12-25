using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Domain;

// Sekcja formularza, która grupuje pola.
public class FormModule : BaseEntity
{
    public Guid TemplateId { get; set; }

    public string Name { get; set; } = "";

    public int SortOrder { get; set; }
}
