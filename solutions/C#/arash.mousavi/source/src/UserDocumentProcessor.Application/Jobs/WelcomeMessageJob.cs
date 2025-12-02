using Microsoft.Extensions.Logging;
using UserDocumentProcessor.Application.Interfaces;

namespace UserDocumentProcessor.Application.Jobs;

public sealed class WelcomeMessageJob
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<WelcomeMessageJob> _logger;

    public WelcomeMessageJob(
        INotificationService notificationService,
        ILogger<WelcomeMessageJob> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid userId, string userName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending welcome message to user {UserId}", userId);
        await _notificationService.SendWelcomeMessageAsync(userId, userName, cancellationToken);
        _logger.LogInformation("Welcome message sent to user {UserId}", userId);
    }
}
