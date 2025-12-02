namespace UserDocumentProcessor.Application.Interfaces;

public interface IBackgroundJobService
{
    string EnqueueWelcomeMessage(Guid userId, string userName);
    string ScheduleDocumentProcessing(Guid documentId, TimeSpan delay);
    string EnqueueCompletionMessage(Guid userId, string userName, string parentJobId);
    void ScheduleRecurringCleanup();
}
