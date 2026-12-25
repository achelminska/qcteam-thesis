using QCteam.SharedKernel;

namespace QCteam.Modules.Forms.Domain;

// Grupa usterek w module: wskazuje węzeł drzewa usterek (DefectTypes). Kontroler widzi w module
// ten węzeł i wszystkie jego potomki, np. moduł "Quality Problems" pokazuje gałąź "Quality Problems".
public class FormModuleDefect : BaseEntity
{
    public Guid ModuleId { get; set; }

    public Guid DefectTypeId { get; set; }

    public int SortOrder { get; set; }
}
