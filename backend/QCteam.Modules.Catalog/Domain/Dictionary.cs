using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

// Słownik wartości wybieranych z listy w formularzach (np. stan opakowania).
public class Dictionary : BaseEntity
{
    public string Name { get; set; } = "";
}
