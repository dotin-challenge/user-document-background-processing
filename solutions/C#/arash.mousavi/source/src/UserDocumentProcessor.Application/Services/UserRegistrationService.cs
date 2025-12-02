using Microsoft.Extensions.Logging;
using UserDocumentProcessor.Application.DTOs;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Domain.Entities;
using UserDocumentProcessor.Domain.Enums;

namespace UserDocumentProcessor.Application.Services;

public sealed class UserRegistrationService
{
    private readonly IUserRepository _userRepository;
    private readonly IDocumentRepository _documentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IBackgroundJobService _backgroundJobService;
    private readonly ILogger<UserRegistrationService> _logger;
    private static readonly TimeSpan DocumentProcessingDelay = TimeSpan.FromSeconds(30);

    public UserRegistrationService(
        IUserRepository userRepository,
        IDocumentRepository documentRepository,
        IFileStorageService fileStorageService,
        IBackgroundJobService backgroundJobService,
        ILogger<UserRegistrationService> logger)
    {
        _userRepository = userRepository;
        _documentRepository = documentRepository;
        _fileStorageService = fileStorageService;
        _backgroundJobService = backgroundJobService;
        _logger = logger;
    }

    public async Task<RegisterUserResponse> RegisterAsync(
        RegisterUserRequest request,
        Stream documentStream,
        string documentFileName,
        CancellationToken cancellationToken = default)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);
        _logger.LogInformation("User {UserId} created with name {UserName}", user.Id, user.Name);

        var storedFilePath = await _fileStorageService.SaveFileAsync(
            documentStream,
            $"{user.Id}_{documentFileName}",
            cancellationToken);

        var document = new Document
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            OriginalFileName = documentFileName,
            StoredFilePath = storedFilePath,
            Status = DocumentStatus.Pending,
            UploadedAt = DateTime.UtcNow
        };

        await _documentRepository.AddAsync(document, cancellationToken);
        _logger.LogInformation("Document {DocumentId} saved for user {UserId}", document.Id, user.Id);

        _backgroundJobService.EnqueueWelcomeMessage(user.Id, user.Name);

        var processingJobId = _backgroundJobService.ScheduleDocumentProcessing(document.Id, DocumentProcessingDelay);

        _backgroundJobService.EnqueueCompletionMessage(user.Id, user.Name, processingJobId);

        return new RegisterUserResponse(
            user.Id,
            "Registered",
            "User registered successfully.");
    }
}
