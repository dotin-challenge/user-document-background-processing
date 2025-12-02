using Microsoft.AspNetCore.Mvc;
using UserDocumentProcessor.Application.DTOs;
using UserDocumentProcessor.Application.Services;

namespace UserDocumentProcessor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserRegistrationService _registrationService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        UserRegistrationService registrationService,
        ILogger<UsersController> logger)
    {
        _registrationService = registrationService;
        _logger = logger;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterUserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromForm] RegisterUserRequest request,
        IFormFile document,
        CancellationToken cancellationToken)
    {
        if (document.Length == 0)
        {
            return BadRequest("Document file is required.");
        }

        _logger.LogInformation("Registration request received for {Email}", request.Email);

        await using var stream = document.OpenReadStream();
        var response = await _registrationService.RegisterAsync(
            request,
            stream,
            document.FileName,
            cancellationToken);

        _logger.LogInformation("User {UserId} registered successfully", response.UserId);

        return CreatedAtAction(nameof(Register), new { userId = response.UserId }, response);
    }
}
