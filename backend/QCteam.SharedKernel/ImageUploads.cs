namespace QCteam.SharedKernel;

// Wspólna obsługa wysyłanych zdjęć (zdjęcia produktów, zdjęcia inspekcji): sprawdzenie pliku, zapis i usunięcie z magazynu.
public static class ImageUploads
{
    // Szybkie sprawdzenie tego, co deklaruje klient (długość i typ); zawartość pliku sprawdza SaveAsync.
    public static Error? Check(long length, string contentType)
    {
        if (length <= 0)
            return Error.Validation("file_required", "File is required.");

        if (length > ImageFormat.MaxBytes)
            return Error.Validation("file_too_large", "A photo can be at most 5 MB.");

        if (!ImageFormat.AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            return Error.Validation("file_type_not_allowed", "Allowed photo formats: JPEG, PNG, WebP.");

        return null;
    }

    // Zapisuje zdjęcie w magazynie i zwraca jego klucz. Klucz budujemy sami (nie z nazwy pliku od klienta),
    // więc nie da się podać ścieżki spoza magazynu.
    public static async Task<Result<string>> SaveAsync(IFileStorage storage, string folder, Guid id, Stream content)
    {
        // plik czytamy do pamięci (max 5 MB), żeby sprawdzić jego zawartość przed zapisem
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer);

        if (buffer.Length > ImageFormat.MaxBytes)
            return Error.Validation("file_too_large", "A photo can be at most 5 MB.");

        var header = buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, 16));
        var extension = ImageFormat.DetectExtension(header);

        if (extension is null)
            return Error.Validation("file_not_image", "The file is not a JPEG, PNG or WebP photo.");

        var key = $"{folder}/{id}{extension}";

        buffer.Position = 0;
        await storage.SaveAsync(key, buffer, CancellationToken.None);

        return key;
    }

    // Usuwa pliki z magazynu; rekord w bazie jest już oznaczony jako usunięty, więc zalegający plik nie przeszkadza użytkownikowi.
    public static async Task DeleteAsync(IFileStorage storage, params string[] keys)
    {
        try
        {
            foreach (var key in keys.Distinct())
                await storage.DeleteAsync(key, CancellationToken.None);
        }
        catch (IOException)
        {
        }
    }
}
