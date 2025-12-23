using BackgroundProcessing.Api.ApiModels;
using BackgroundProcessing.Application;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Runtime.Intrinsics.Arm;

namespace BackgroundProcessing.Api.Controllers;

[ApiController, Route("api/[controller]/[action]")]
public class UsersController(IUserRegistrationService userRegistrationService): ControllerBase
{
    private readonly IUserRegistrationService _userRegistrationService = userRegistrationService;

    [HttpPost]
    public async Task<IActionResult> RegisterAsync([FromForm] RegisterRequest request)
    {
        using var stream = new MemoryStream();
        request.Document.CopyTo(stream);
        var buffer = new byte[stream.Length];
        await stream.ReadAsync(buffer);
        await _userRegistrationService.RegisterAsync();
        return Created();
    }

    
}
