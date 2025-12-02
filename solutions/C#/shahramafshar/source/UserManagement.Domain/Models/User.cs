using System;
using System.Collections.Generic;
using System.Text;

namespace UserManagement.Domain.Models;


public class User
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public UserDocument? Document { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
