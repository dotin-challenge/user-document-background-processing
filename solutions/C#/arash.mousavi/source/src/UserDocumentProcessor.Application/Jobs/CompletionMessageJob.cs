using Microsoft.Extensions.Logging;
using UserDocumentProcessor.Application.Interfaces;

namespace UserDocumentProcessor.Application.Jobs;

public sealed class CompletionMessageJob
{
    private readonly INotificationService _notificationService;
    private readonly ILogger<CompletionMessageJob> _logger;

    public CompletionMessageJob(
        INotificationService notificationService,
        ILogger<CompletionMessageJob> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid userId, string userName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending completion message to user {UserId}", userId);
        await _notificationService.SendCompletionMessageAsync(userId, userName, cancellationToken);
        _logger.LogInformation("Completion message sent to user {UserId}", userId);
    }
}
