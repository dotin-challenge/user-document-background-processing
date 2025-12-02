namespace UserManagement.Application.Interfaces;

public interface IProcessFileJob
{
	Task RunAsync(Guid userId);
}
