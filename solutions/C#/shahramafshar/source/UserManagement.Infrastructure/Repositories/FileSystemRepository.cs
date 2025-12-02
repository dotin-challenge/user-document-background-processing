using System.Text.RegularExpressions;

namespace UserManagement.Infrastructure.Repositories;

public class FileSystemRepository : IFileRepository
{
    private readonly string _root = Path.Combine(AppContext.BaseDirectory, "storage");

    public FileSystemRepository()
    {
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveOriginalAsync(Guid userId, Stream fileStream, string fileName)
    {
        var dir = Path.Combine(_root, userId.ToString(), "original");
        Directory.CreateDirectory(dir);
        var safeName = Sanitize(fileName);
        var path = Path.Combine(dir, safeName);
        using var fs = File.Create(path);
        await fileStream.CopyToAsync(fs);
        return path;
    }

    public async Task<string> SavePdfAsync(Guid userId, Stream pdfStream, string fileName)
    {
        var dir = Path.Combine(_root, userId.ToString(), "pdf");
        Directory.CreateDirectory(dir);
        var safeName = Path.ChangeExtension(Sanitize(fileName), ".pdf");
        var path = Path.Combine(dir, safeName);
        using var fs = File.Create(path);
        await pdfStream.CopyToAsync(fs);
        return path;
    }

    public void Delete(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
    }

    public IEnumerable<string> EnumerateFiles(string root, string searchPattern)
    {
        var dir = Path.Combine(_root, root);
        if (!Directory.Exists(dir)) yield break;
        foreach (var f in Directory.EnumerateFiles(dir, searchPattern, SearchOption.AllDirectories))
            yield return f;
    }

    public bool Exists(string path) => File.Exists(path);

    private static string Sanitize(string name) =>
        Regex.Replace(name, @"[^a-zA-Z0-9_\.-]", "_");
}