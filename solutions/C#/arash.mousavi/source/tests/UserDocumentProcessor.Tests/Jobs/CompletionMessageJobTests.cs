using Microsoft.Extensions.Logging;
using Moq;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Application.Jobs;

namespace UserDocumentProcessor.Tests.Jobs;

public class CompletionMessageJobTests
{
    private readonly Mock<INotificationService> _notificationServiceMock;
    private readonly Mock<ILogger<CompletionMessageJob>> _loggerMock;
    private readonly CompletionMessageJob _sut;

    public CompletionMessageJobTests()
    {
        _notificationServiceMock = new Mock<INotificationService>();
        _loggerMock = new Mock<ILogger<CompletionMessageJob>>();

        _sut = new CompletionMessageJob(
            _notificationServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldSendCompletionMessage()
    {
        var userId = Guid.NewGuid();
        const string userName = "John Doe";

        await _sut.ExecuteAsync(userId, userName);

        _notificationServiceMock.Verify(x => x.SendCompletionMessageAsync(
            userId, userName, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldPassCancellationToken()
    {
        var userId = Guid.NewGuid();
        const string userName = "Jane Doe";
        using var cts = new CancellationTokenSource();

        await _sut.ExecuteAsync(userId, userName, cts.Token);

        _notificationServiceMock.Verify(x => x.SendCompletionMessageAsync(
            userId, userName, cts.Token), Times.Once);
    }
}
