using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

// Rodzaj usterki w drzewie (np. "Quality Problems" -> "Uszkodzenia mechaniczne").
// Może być ogólny albo przypisany do kategorii LUB produktu (nie obu naraz).
public class DefectType : BaseEntity
{
    // usterka nadrzędna; null = korzeń drzewa
    public Guid? ParentId { get; set; }

    public string Name { get; set; } = "";

    // dozwolona tolerancja usterki
    public decimal Tolerance { get; set; }

    public Guid? CategoryId { get; set; }
    public Guid? ProductId { get; set; }
}
