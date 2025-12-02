namespace UserManagement.Infrastructure.Repositories;

public interface IFileRepository
{
    Task<string> SaveOriginalAsync(Guid userId, Stream fileStream, string fileName);
    Task<string> SavePdfAsync(Guid userId, Stream pdfStream, string fileName);
    void Delete(string path);
    IEnumerable<string> EnumerateFiles(string root, string searchPattern);
    bool Exists(string path);
}
