using Hangfire;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Application.Jobs;

namespace UserDocumentProcessor.Infrastructure.Hangfire;

public sealed class HangfireBackgroundJobService : IBackgroundJobService
{
    public string EnqueueWelcomeMessage(Guid userId, string userName)
    {
        return BackgroundJob.Enqueue<WelcomeMessageJob>(
            job => job.ExecuteAsync(userId, userName, CancellationToken.None));
    }

    public string ScheduleDocumentProcessing(Guid documentId, TimeSpan delay)
    {
        return BackgroundJob.Schedule<DocumentProcessingJob>(
            job => job.ExecuteAsync(documentId, CancellationToken.None),
            delay);
    }

    public string EnqueueCompletionMessage(Guid userId, string userName, string parentJobId)
    {
        return BackgroundJob.ContinueJobWith<CompletionMessageJob>(
            parentJobId,
            job => job.ExecuteAsync(userId, userName, CancellationToken.None));
    }

    public void ScheduleRecurringCleanup()
    {
        RecurringJob.AddOrUpdate<CleanupJob>(
            "nightly-cleanup",
            job => job.ExecuteAsync(CancellationToken.None),
            "0 0 * * *",
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });
    }
}
