using Hangfire;
using Hangfire.SqlServer;
using Serilog;
using UserManagement.Application.Interfaces;
using UserManagement.Application.Services;
using UserManagement.Domain.Repositories;
using UserManagement.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- پیکربندی Serilog ---
Log.Logger = new LoggerConfiguration()
	.Enrich.FromLogContext()
	.WriteTo.Console()
	.WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
	.CreateLogger();

builder.Host.UseSerilog();


// --- پیکربندی Hangfire با SQL Server ---
builder.Services.AddHangfire(config =>
{
    config.UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSqlServerStorage(builder.Configuration.GetConnectionString("HangfireConnection"),
              new SqlServerStorageOptions
              {
                  PrepareSchemaIfNecessary = true,   // اگر جدول‌ها وجود نداشتند ساخته می‌شوند
                  QueuePollInterval = TimeSpan.FromSeconds(15), // فاصله بررسی صف
                  SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                  CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                  UseRecommendedIsolationLevel = true
              });
});
builder.Services.AddHangfireServer();


// --- وابستگی‌ها ---
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<IFileRepository, FileSystemRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFileService,FileService>();

// --- Jobها ---
builder.Services.AddScoped<IWelcomeJob,WelcomeJob>();
builder.Services.AddScoped<IProcessFileJob,ProcessFileJob>();
builder.Services.AddScoped<ICompletionJob, CompletionJob>();
builder.Services.AddScoped<INightlyCleanupJob, NightlyCleanupJob>();


var app = builder.Build();

// --- Swagger ---
app.UseSwagger();
app.UseSwaggerUI();

// --- Routing ---
app.UseRouting();
app.UseAuthorization();

// --- Hangfire Dashboard ---
app.UseHangfireDashboard("/jobs");

// --- Job زمان‌بندی‌شده پاکسازی شبانه ---
RecurringJob.AddOrUpdate<NightlyCleanupJob>(
    "nightly-cleanup",
    job => job.RunAsync(),
    "0 0 * * *" // هر شب رأس ۰۰:۰۰
);

app.MapControllers();

app.Run();
