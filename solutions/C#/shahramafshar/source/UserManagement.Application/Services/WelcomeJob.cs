using Hangfire;
using Microsoft.Extensions.Logging;
using UserManagement.Application.Interfaces;
using UserManagement.Infrastructure.Hangfire;

namespace UserManagement.Application.Services;

public class WelcomeJob: IWelcomeJob
{
    private readonly IUserService _users;
	private readonly ILogger<WelcomeJob> _logger;

	public WelcomeJob(IUserService users, ILogger<WelcomeJob> logger)
	{
		_users = users;
		_logger = logger;
	}

	[AutomaticRetry(Attempts = RetryPolicy.Attempts, DelaysInSeconds = new[] { 0, 300, 600 })]
    public Task SendAsync(Guid userId)
    {
		var user = _users.Get(userId);
		if (user is null)
		{
			_logger.LogWarning("User not found");
         throw new InvalidOperationException("User not found");
		}

		_logger.LogInformation("کاربر عزیز، خوش آمدید!"); // یا ارسال ایمیل/پیام
        return Task.CompletedTask;
    }
}
