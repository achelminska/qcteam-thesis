using QCteam.SharedKernel;

namespace QCteam.Modules.Catalog.Domain;

// Tabela łącząca: który dostawca dostarcza który produkt (wiele do wielu).
// Usuwanie jest miękkie (DeletedAt), a para ProductId + SupplierId jest unikalna wśród nieusuniętych.
public class ProductSupplier : BaseEntity
{
    public Guid ProductId { get; set; }
    public Guid SupplierId { get; set; }
}
