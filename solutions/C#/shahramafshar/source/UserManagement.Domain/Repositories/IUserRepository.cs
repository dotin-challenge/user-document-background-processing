using UserManagement.Domain.Models;

namespace UserManagement.Domain.Repositories;

public interface IUserRepository
{
	User Add(User user);
	User? Get(Guid id);
	void Update(User user);
	IEnumerable<User> GetAll();
}
