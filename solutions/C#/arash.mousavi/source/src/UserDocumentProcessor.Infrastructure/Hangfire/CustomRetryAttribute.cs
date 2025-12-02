using Hangfire;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;

namespace UserDocumentProcessor.Infrastructure.Hangfire;

public sealed class CustomRetryAttribute : JobFilterAttribute, IElectStateFilter, IApplyStateFilter
{
    private const int MaxRetryAttempts = 2;
    private static readonly int[] RetryDelaysInSeconds = [300, 600];
    
    public void OnStateElection(ElectStateContext context)
    {
        if (context.CandidateState is not FailedState failedState)
        {
            return;
        }

        var retryAttempt = context.GetJobParameter<int>("RetryCount");

        if (retryAttempt < MaxRetryAttempts)
        {
            var delay = TimeSpan.FromSeconds(RetryDelaysInSeconds[retryAttempt]);
            context.SetJobParameter("RetryCount", retryAttempt + 1);

            var scheduledState = new ScheduledState(delay)
            {
                Reason = $"Retry attempt {retryAttempt + 1} of {MaxRetryAttempts}. Scheduled after {delay.TotalMinutes} minutes."
            };

            context.CandidateState = scheduledState;
        }
    }

    public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
    }

    public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
    {
    }
}
