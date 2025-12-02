using UserManagement.Domain.Models;

namespace UserManagement.Application.Interfaces
{
	public interface IFileService
	{
		Task<string> SimulateConvertToPdfAsync(User user);
	}
}