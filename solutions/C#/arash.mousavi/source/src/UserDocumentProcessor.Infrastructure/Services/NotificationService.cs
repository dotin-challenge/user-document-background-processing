using Microsoft.Extensions.Logging;
using UserDocumentProcessor.Application.Interfaces;

namespace UserDocumentProcessor.Infrastructure.Services;

public sealed class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendWelcomeMessageAsync(Guid userId, string userName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Welcome {UserName}!", userName);
        return Task.CompletedTask;
    }

    public Task SendCompletionMessageAsync(Guid userId, string userName, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Dear {UserName}, your document has been processed and is now available.", userName);
        return Task.CompletedTask;
    }
}
