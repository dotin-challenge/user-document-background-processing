using System.Text;
using UserManagement.Domain.Models;
using UserManagement.Infrastructure.Repositories;

namespace UserManagement.Application.Services;

public class FileService
{
    private readonly IFileRepository _files;

    public FileService(IFileRepository files)
    {
        _files = files;
    }

    // شبیه‌سازی تبدیل PDF: ایجاد یک فایل متنی ساده با پسوند pdf
    public async Task<string> SimulateConvertToPdfAsync(User user)
    {
        var inputPath = user.Document!.OriginalFilePath;
        var name = Path.GetFileName(inputPath);
        var content = $"PDF Simulation for user {user.FullName} ({user.Email})\nSource: {name}\nDate: {DateTime.UtcNow:O}";
        await using var ms = new MemoryStream(Encoding.UTF8.GetBytes(content));
        return await _files.SavePdfAsync(user.Id, ms, name);
    }
}
