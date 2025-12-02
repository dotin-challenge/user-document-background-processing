using UserManagement.Domain.Models;

namespace UserManagement.Application.Interfaces
{
	public interface IUserService
	{
		IEnumerable<User> All();
		User Create(string fullName, string email, string originalPath);
		User? Get(Guid id);
		void Update(User user);
	}
}