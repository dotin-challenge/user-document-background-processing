namespace UserManagement.Infrastructure.Hangfire;

public static class RetryPolicy
{
    public const int Attempts = 3;
    public static int[] DelaysInSeconds = new[] { 0, 300, 600 };
}
