namespace UserManagement.Application.Interfaces;


public interface INightlyCleanupJob
{
	Task RunAsync();
}
