using Hangfire;
using Hangfire.InMemory;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Infrastructure;
using UserDocumentProcessor.Infrastructure.Hangfire;
using UserDocumentProcessor.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<FileStorageOptions>(options =>
{
    options.BasePath = builder.Configuration.GetValue<string>("FileStorage:BasePath") ?? "uploads";
});

builder.Services.AddInfrastructure();

builder.Services.AddHangfire(config =>
{
    config.UseInMemoryStorage();
    config.UseFilter(new CustomRetryAttribute());
});

builder.Services.AddHangfireServer(options =>
{
    options.Queues = ["critical", "default", "low"];
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHangfireDashboard("/hangfire");

app.UseHttpsRedirection();
app.MapControllers();

var backgroundJobService = app.Services.CreateScope().ServiceProvider.GetRequiredService<IBackgroundJobService>();
backgroundJobService.ScheduleRecurringCleanup();

app.Run();

public partial class Program { }
