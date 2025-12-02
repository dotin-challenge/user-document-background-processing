namespace UserManagement.Application.Interfaces;

public interface IWelcomeJob
{
	Task SendAsync(Guid userId);
}
