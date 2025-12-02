namespace UserManagement.API.DTOs;



public class RegisterUserRequest
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public IFormFile Document { get; set; } = default!;
}