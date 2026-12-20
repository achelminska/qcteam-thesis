using QCteam.SharedKernel;

namespace QCteam.Infrastructure.Storage;

// Magazyn plików na dysku serwera. Wszystko leży pod jednym katalogiem głównym (Storage:RootPath).
public class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(string rootPath) => _root = Path.GetFullPath(rootPath);

    public async Task SaveAsync(string key, Stream content, CancellationToken ct)
    {
        var path = ResolvePath(key);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        await using var file = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(file, ct);
    }

    public Task<Stream?> OpenReadAsync(string key, CancellationToken ct)
    {
        var path = ResolvePath(key);

        if (!File.Exists(path))
            return Task.FromResult<Stream?>(null);

        return Task.FromResult<Stream?>(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read));
    }

    public Task DeleteAsync(string key, CancellationToken ct)
    {
        var path = ResolvePath(key);

        if (File.Exists(path))
            File.Delete(path);

        return Task.CompletedTask;
    }

    // Klucz nigdy nie pochodzi od użytkownika, ale na wszelki wypadek nie wypuszczamy się poza katalog główny
    // (ochrona przed "../" w kluczu).
    private string ResolvePath(string key)
    {
        var path = Path.GetFullPath(Path.Combine(_root, key));

        if (!path.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("The file key points outside the storage.");

        return path;
    }
}
