namespace QCteam.Modules.Catalog.Features.ProductPhotos;

// Reguły dotyczące zdjęć: dozwolone formaty, limit rozmiaru i rozpoznawanie formatu po zawartości pliku.
public static class ImageFormat
{
    public const long MaxBytes = 5 * 1024 * 1024;

    public static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    // Typ z nagłówka żądania łatwo podrobić, więc o formacie decydują pierwsze bajty pliku.
    // Zwraca rozszerzenie (z kropką) albo null, gdy to nie JPEG, PNG ani WebP.
    public static string? DetectExtension(ReadOnlySpan<byte> header)
    {
        if (header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            return ".jpg";

        if (header.Length >= 8 && header[..8].SequenceEqual(PngSignature))
            return ".png";

        // WebP: "RIFF" + 4 bajty rozmiaru + "WEBP"
        if (header.Length >= 12 && header[..4].SequenceEqual("RIFF"u8) && header.Slice(8, 4).SequenceEqual("WEBP"u8))
            return ".webp";

        return null;
    }

    // Typ odpowiedzi wynika z rozszerzenia klucza (w bazie nie trzymamy osobnej kolumny na typ).
    public static string ContentTypeFor(string key) => Path.GetExtension(key).ToLowerInvariant() switch
    {
        ".jpg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };
}
