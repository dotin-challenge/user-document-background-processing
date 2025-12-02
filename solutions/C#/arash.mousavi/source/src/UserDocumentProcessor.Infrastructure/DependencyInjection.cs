using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Application.Jobs;
using UserDocumentProcessor.Application.Services;
using UserDocumentProcessor.Infrastructure.Hangfire;
using UserDocumentProcessor.Infrastructure.Persistence;
using UserDocumentProcessor.Infrastructure.Services;

namespace UserDocumentProcessor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string databaseName = "UserDocumentDb")
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();

        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDocumentProcessingService, DocumentProcessingService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IBackgroundJobService, HangfireBackgroundJobService>();

        services.AddScoped<UserRegistrationService>();

        services.AddScoped<WelcomeMessageJob>();
        services.AddScoped<DocumentProcessingJob>();
        services.AddScoped<CompletionMessageJob>();
        services.AddScoped<CleanupJob>();

        return services;
    }
}
