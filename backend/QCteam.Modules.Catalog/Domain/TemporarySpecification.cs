using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

// Tymczasowa zmiana normy (albo tymczasowa nowa norma) z datą wygaśnięcia, dla produktu ALBO kategorii.
// Nie jest usuwana: po zakończeniu zostaje jako historia (EndedAt, EndedHow).
public class TemporarySpecification : BaseEntity
{
    // istniejąca norma, którą zmieniamy; puste, gdy to nowa norma albo wskazanie po nazwie
    public Guid? SpecificationId { get; set; }

    // nazwa normy; wymagana, gdy SpecificationId jest puste (wtedy to nazwa nowej normy)
    public string? SpecName { get; set; }

    public Guid? ProductId { get; set; }
    public Guid? CategoryId { get; set; }

    public decimal? Min { get; set; }
    public decimal? Max { get; set; }

    public string Unit { get; set; } = "";
    public string? Note { get; set; }

    // termin ustawiony z góry przez Heada (plan)
    public DateTime ExpiresAt { get; set; }

    // moment, w którym norma faktycznie przestała obowiązywać; puste = nadal obowiązuje
    public DateTime? EndedAt { get; set; }
    public SpecificationEndedHow? EndedHow { get; set; }
}
