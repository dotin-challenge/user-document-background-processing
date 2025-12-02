namespace UserDocumentProcessor.Application.Interfaces;

public interface INotificationService
{
    Task SendWelcomeMessageAsync(Guid userId, string userName, CancellationToken cancellationToken = default);
    Task SendCompletionMessageAsync(Guid userId, string userName, CancellationToken cancellationToken = default);
}
