using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

public class Product : BaseEntity
{
    // numer artykułu, unikalny także wśród produktów nieaktywnych
    public string ArticleId { get; set; } = "";

    public string Name { get; set; } = "";

    // produkt należy do jednej kategorii
    public Guid CategoryId { get; set; }

    public bool IsBio { get; set; }

    // kody kreskowe: CU = opakowanie konsumenckie, TU = karton/skrzynka z kilkoma CU
    public string? BarcodeCu { get; set; }
    public string? BarcodeTu { get; set; }

    public int? CusPerTu { get; set; }
    public int? PiecesPerCu { get; set; }
    public decimal? WeightPerCu { get; set; }

    // link do produktu w aplikacji konsumenckiej
    public string? ConsumerAppUrl { get; set; }
}
