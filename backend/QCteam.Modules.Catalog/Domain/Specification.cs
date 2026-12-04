using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

// Norma jakościowa (min i max) dla produktu ALBO dla całej kategorii (dokładnie jedno z dwóch).
public class Specification : BaseEntity
{
    public Guid? ProductId { get; set; }
    public Guid? CategoryId { get; set; }

    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public SpecificationBasis Basis { get; set; }

    // wystarczy jedna granica, mogą być obie
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }
}
