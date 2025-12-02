using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using UserDocumentProcessor.Application.DTOs;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Application.Services;
using UserDocumentProcessor.Domain.Entities;

namespace UserDocumentProcessor.Tests.Services;

public class UserRegistrationServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IDocumentRepository> _documentRepositoryMock;
    private readonly Mock<IFileStorageService> _fileStorageServiceMock;
    private readonly Mock<IBackgroundJobService> _backgroundJobServiceMock;
    private readonly Mock<ILogger<UserRegistrationService>> _loggerMock;
    private readonly UserRegistrationService _sut;

    public UserRegistrationServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _documentRepositoryMock = new Mock<IDocumentRepository>();
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _backgroundJobServiceMock = new Mock<IBackgroundJobService>();
        _loggerMock = new Mock<ILogger<UserRegistrationService>>();

        _sut = new UserRegistrationService(
            _userRepositoryMock.Object,
            _documentRepositoryMock.Object,
            _fileStorageServiceMock.Object,
            _backgroundJobServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_ShouldCreateUserAndDocument()
    {
        var request = new RegisterUserRequest("John Doe", "john@example.com");
        using var stream = new MemoryStream([1, 2, 3]);
        var fileName = "document.pdf";

        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User u, CancellationToken _) => u);

        _fileStorageServiceMock
            .Setup(x => x.SaveFileAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("uploads/test_document.pdf");

        _documentRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Document d, CancellationToken _) => d);

        _backgroundJobServiceMock
            .Setup(x => x.ScheduleDocumentProcessing(It.IsAny<Guid>(), It.IsAny<TimeSpan>()))
            .Returns("job-123");

        var result = await _sut.RegisterAsync(request, stream, fileName);

        result.Should().NotBeNull();
        result.Status.Should().Be("Registered");
        result.Message.Should().Be("User registered successfully.");
        result.UserId.Should().NotBeEmpty();

        _userRepositoryMock.Verify(x => x.AddAsync(It.Is<User>(u =>
            u.Name == "John Doe" && u.Email == "john@example.com"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldEnqueueWelcomeMessage()
    {
        var request = new RegisterUserRequest("Jane Doe", "jane@example.com");
        using var stream = new MemoryStream([1, 2, 3]);

        SetupMocks();

        await _sut.RegisterAsync(request, stream, "doc.pdf");

        _backgroundJobServiceMock.Verify(x => x.EnqueueWelcomeMessage(
            It.IsAny<Guid>(),
            "Jane Doe"), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldScheduleDocumentProcessingWith30SecondDelay()
    {
        var request = new RegisterUserRequest("Test User", "test@example.com");
        using var stream = new MemoryStream([1, 2, 3]);

        SetupMocks();

        await _sut.RegisterAsync(request, stream, "doc.pdf");

        _backgroundJobServiceMock.Verify(x => x.ScheduleDocumentProcessing(
            It.IsAny<Guid>(),
            TimeSpan.FromSeconds(30)), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldEnqueueCompletionMessageAsContinuation()
    {
        var request = new RegisterUserRequest("Test User", "test@example.com");
        using var stream = new MemoryStream([1, 2, 3]);
        const string processingJobId = "processing-job-456";

        SetupMocks();
        _backgroundJobServiceMock
            .Setup(x => x.ScheduleDocumentProcessing(It.IsAny<Guid>(), It.IsAny<TimeSpan>()))
            .Returns(processingJobId);

        await _sut.RegisterAsync(request, stream, "doc.pdf");

        _backgroundJobServiceMock.Verify(x => x.EnqueueCompletionMessage(
            It.IsAny<Guid>(),
            "Test User",
            processingJobId), Times.Once);
    }

    private void SetupMocks()
    {
        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User u, CancellationToken _) => u);

        _fileStorageServiceMock
            .Setup(x => x.SaveFileAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("uploads/test.pdf");

        _documentRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Document d, CancellationToken _) => d);

        _backgroundJobServiceMock
            .Setup(x => x.ScheduleDocumentProcessing(It.IsAny<Guid>(), It.IsAny<TimeSpan>()))
            .Returns("job-id");
    }
}
