namespace QCteam.SharedKernel;

// Magazyn plików. Moduły znają tylko ten interfejs, a gdzie pliki naprawdę leżą (dysk, chmura), wie Infrastructure.
// W bazie trzymamy wyłącznie klucz pliku (np. "products/<id>/<id>.jpg").
public interface IFileStorage
{
    Task SaveAsync(string key, Stream content, CancellationToken ct);

    // zwraca null, gdy pliku nie ma
    Task<Stream?> OpenReadAsync(string key, CancellationToken ct);

    Task DeleteAsync(string key, CancellationToken ct);
}
