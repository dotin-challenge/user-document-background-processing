using Hangfire;
using Microsoft.AspNetCore.Mvc;
using UserManagement.API.DTOs;
using UserManagement.Application.Jobs;
using UserManagement.Application.Services;
using UserManagement.Infrastructure.Repositories;

namespace UserManagement.API.Controllers;


[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;
    private readonly IFileRepository _files;
    private readonly ILogger<UsersController> _logger;

	public UsersController(UserService userService, IFileRepository files, ILogger<UsersController> logger)
	{
		_userService = userService;
		_files = files;
		_logger = logger;
	}

	[HttpPost("register")]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromForm] RegisterUserRequest request)
    {
        _logger.LogInformation("inflow UsersController action Register");
        if (request.Document == null || request.Document.Length == 0)
        {
            _logger.LogInformation("document empty");
            return BadRequest("فایل مدرک الزامی است.");

        }

        // ذخیره فایل
        await using var stream = request.Document.OpenReadStream();
        var originalPath = await _files.SaveOriginalAsync(Guid.NewGuid(), stream, request.Document.FileName);

        // ایجاد کاربر و ذخیره وضعیت
        var user = _userService.Create(request.FullName, request.Email, originalPath);
        _logger.LogInformation("user create and state save");


        // صف‌گذاری Job خوش‌آمدگویی (بلافاصله)
        BackgroundJob.Enqueue<WelcomeJob>(job => job.SendAsync(user.Id));

        // صف‌گذاری Job پردازش فایل با تأخیر ۳۰ ثانیه
        BackgroundJob.Schedule<ProcessFileJob>(job => job.RunAsync(user.Id), TimeSpan.FromSeconds(30));

		_logger.LogInformation("outflow UsersController action Register");
		// پاسخ فوری 201 Created
		return CreatedAtAction(nameof(Get), new { id = user.Id }, new
        {
            userId = user.Id,
            status = "Registered",
            message = "ثبت‌نام با موفقیت انجام شد."
        });
    }

    [HttpGet("{id:guid}")]
    public IActionResult Get([FromRoute] Guid id)
    {
		_logger.LogInformation("inflow UsersController action Get");
		var user = _userService.Get(id);
        if (user == null)
        {
            _logger.LogInformation("user NotFound!!");
            return NotFound();
        }
		_logger.LogInformation("inflow UsersController action Get");
		return Ok(new
        {
            user.Id,
            user.FullName,
            user.Email,
            Document = new
            {
                Status = user.Document?.Status.ToString(),
                OriginalFile = user.Document?.OriginalFilePath,
                PdfFile = user.Document?.PdfFilePath,
                Error = user.Document?.LastError
            },
            CreatedAt = user.CreatedAt
        });


    }
}