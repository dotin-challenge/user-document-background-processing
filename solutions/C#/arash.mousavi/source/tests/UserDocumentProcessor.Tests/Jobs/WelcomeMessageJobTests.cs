using Microsoft.Extensions.Logging;
using Moq;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Application.Jobs;

namespace UserDocumentProcessor.Tests.Jobs;

public class WelcomeMessageJobTests
{
    private readonly Mock<INotificationService> _notificationServiceMock;
    private readonly Mock<ILogger<WelcomeMessageJob>> _loggerMock;
    private readonly WelcomeMessageJob _sut;

    public WelcomeMessageJobTests()
    {
        _notificationServiceMock = new Mock<INotificationService>();
        _loggerMock = new Mock<ILogger<WelcomeMessageJob>>();

        _sut = new WelcomeMessageJob(
            _notificationServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldSendWelcomeMessage()
    {
        var userId = Guid.NewGuid();
        const string userName = "John Doe";

        await _sut.ExecuteAsync(userId, userName);

        _notificationServiceMock.Verify(x => x.SendWelcomeMessageAsync(
            userId, userName, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldPassCancellationToken()
    {
        var userId = Guid.NewGuid();
        const string userName = "Jane Doe";
        using var cts = new CancellationTokenSource();

        await _sut.ExecuteAsync(userId, userName, cts.Token);

        _notificationServiceMock.Verify(x => x.SendWelcomeMessageAsync(
            userId, userName, cts.Token), Times.Once);
    }
}
