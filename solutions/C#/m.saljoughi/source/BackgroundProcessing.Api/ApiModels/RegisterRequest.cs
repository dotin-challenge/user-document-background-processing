namespace BackgroundProcessing.Api.ApiModels;

public class RegisterRequest
{
    public IFormFile Document { get; set; }
    public string Name { get; set;  }
    public string Email { get; set; }
}
