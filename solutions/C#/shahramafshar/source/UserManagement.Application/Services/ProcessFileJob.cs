using Hangfire;
using Microsoft.Extensions.Logging;
using UserManagement.Application.Interfaces;
using UserManagement.Domain.Enums;
using UserManagement.Infrastructure.Hangfire;

namespace UserManagement.Application.Services;

public class ProcessFileJob: IProcessFileJob
{
    private readonly IUserService _users;
    private readonly IFileService _files;
	private readonly ILogger<ProcessFileJob> _logger;


	public ProcessFileJob(IUserService users, IFileService files, ILogger<ProcessFileJob> logger)
	{
		_users = users;
		_files = files;
		_logger = logger;

	}

	[AutomaticRetry(Attempts = RetryPolicy.Attempts, DelaysInSeconds = new[] { 0, 300, 600 })]
    public async Task RunAsync(Guid userId)
    {
		var user = _users.Get(userId);
		if (user is null)
		{
			_logger.LogWarning("User not found");
			throw new InvalidOperationException("User not found");
		}

        if (user.Document == null)
        {
            _logger.LogInformation("No document");
            throw new InvalidOperationException("No document");
        }

        user.Document.Status = DocumentStatus.Processing;
        _users.Update(user);
        _logger.LogInformation("user update");

        try
        {
            var pdfPath = await _files.SimulateConvertToPdfAsync(user);
            user.Document.PdfFilePath = pdfPath;
            user.Document.Status = DocumentStatus.Processed;
            _users.Update(user);

            // ثبت Job پیام تکمیلی
            BackgroundJob.Enqueue<ICompletionJob>(j => j.SendAsync(userId));
        }
        catch (Exception ex)
        {
            user.Document.Status = DocumentStatus.Failed;
            user.Document.LastError = ex.Message;
            _users.Update(user);
          _logger.LogError($"Processing failed: {ex}");
            throw; // اجازه به Retry
        }
    }
}
