using System.Collections.Concurrent;
using UserManagement.Domain.Models;
using UserManagement.Domain.Repositories;

namespace UserManagement.Infrastructure.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<Guid, User> _store = new();

    public User Add(User user)
    {
        _store[user.Id] = user;
        return user;
    }

    public User? Get(Guid id) => _store.TryGetValue(id, out var u) ? u : null;

    public void Update(User user) => _store[user.Id] = user;

    public IEnumerable<User> GetAll() => _store.Values;
}
