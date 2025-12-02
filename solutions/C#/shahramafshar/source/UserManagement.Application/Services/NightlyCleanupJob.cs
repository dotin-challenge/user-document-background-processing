using Microsoft.Extensions.Logging;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Enums;
using UserManagement.Domain.Repositories;
using UserManagement.Infrastructure.Repositories;

namespace UserManagement.Application.Services;

public class NightlyCleanupJob: INightlyCleanupJob
{
    private readonly IUserRepository _users;
    private readonly IFileRepository _files;
	private readonly ILogger<NightlyCleanupJob> _logger;

	public NightlyCleanupJob(IUserRepository users, IFileRepository files, ILogger<NightlyCleanupJob> logger)
	{
		_users = users;
		_files = files;
		_logger = logger;
	}

	// پاکسازی: فایل‌های ناقص، بلااستفاده، قدیمی بدون کاربر
	public Task RunAsync()
    {
        _logger.LogInformation("Nightly cleanup started...");
		foreach (var user in _users.GetAll())
        {
            var doc = user.Document;
            if (doc == null) continue;

            // حذف فایل‌های ناقص (Failed)
            if (doc.Status == DocumentStatus.Failed && !string.IsNullOrEmpty(doc.OriginalFilePath))
            {
                _files.Delete(doc.OriginalFilePath);
                _logger.LogInformation($"Deleted failed original for user {user.Id}");
            }

            // فایل‌های بلااستفاده: اگر PDF تولید شده ولی فایل اصلی باقی مانده
            if (doc.Status == DocumentStatus.Processed && !string.IsNullOrEmpty(doc.OriginalFilePath))
            {
                _files.Delete(doc.OriginalFilePath);
                doc.OriginalFilePath = string.Empty;
                _logger.LogInformation("delete file pdf not use");
            }
        }

        // مثال: حذف فایل‌های قدیمی بدون کاربر (در پوشه storage/orphans/)
        foreach (var f in _files.EnumerateFiles("orphans", "*.*"))
        {
            _files.Delete(f);
            _logger.LogInformation($"Deleted orphan file {f}");
        }

        _logger.LogInformation("Nightly cleanup finished.");
        return Task.CompletedTask;
    }
}
