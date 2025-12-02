using System;
using System.Collections.Generic;
using UserManagement.Domain.Models;
using UserManagement.Infrastructure.Repositories;

namespace UserManagement.Application.Services;


public class UserService
{
    private readonly IUserRepository _users;

    public UserService(IUserRepository users)
    {
        _users = users;
    }

    public User Create(string fullName, string email, string originalPath)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = fullName,
            Email = email,
            Document = new UserDocument
            {
                UserId = Guid.NewGuid(), // logical relation, could be user.Id
                OriginalFilePath = originalPath
            }
        };
        user.Document!.UserId = user.Id;
        _users.Add(user);
        return user;
    }

    public User? Get(Guid id) => _users.Get(id);

    public void Update(User user) => _users.Update(user);

    public IEnumerable<User> All() => _users.GetAll();
}