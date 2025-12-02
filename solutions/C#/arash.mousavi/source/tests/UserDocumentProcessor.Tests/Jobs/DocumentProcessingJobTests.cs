using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Application.Jobs;
using UserDocumentProcessor.Domain.Entities;
using UserDocumentProcessor.Domain.Enums;

namespace UserDocumentProcessor.Tests.Jobs;

public class DocumentProcessingJobTests
{
    private readonly Mock<IDocumentRepository> _documentRepositoryMock;
    private readonly Mock<IDocumentProcessingService> _documentProcessingServiceMock;
    private readonly Mock<ILogger<DocumentProcessingJob>> _loggerMock;
    private readonly DocumentProcessingJob _sut;

    public DocumentProcessingJobTests()
    {
        _documentRepositoryMock = new Mock<IDocumentRepository>();
        _documentProcessingServiceMock = new Mock<IDocumentProcessingService>();
        _loggerMock = new Mock<ILogger<DocumentProcessingJob>>();

        _sut = new DocumentProcessingJob(
            _documentRepositoryMock.Object,
            _documentProcessingServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldProcessDocumentAndUpdateStatus()
    {
        var documentId = Guid.NewGuid();
        var document = new Document
        {
            Id = documentId,
            UserId = Guid.NewGuid(),
            StoredFilePath = "uploads/test.docx",
            Status = DocumentStatus.Pending
        };

        _documentRepositoryMock
            .Setup(x => x.GetByIdAsync(documentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(document);

        _documentProcessingServiceMock
            .Setup(x => x.ConvertToPdfAsync(document.StoredFilePath, It.IsAny<CancellationToken>()))
            .ReturnsAsync("uploads/test.pdf");

        await _sut.ExecuteAsync(documentId);

        document.Status.Should().Be(DocumentStatus.Completed);
        document.PdfFilePath.Should().Be("uploads/test.pdf");
        document.ProcessedAt.Should().NotBeNull();

        _documentRepositoryMock.Verify(x => x.UpdateAsync(
            It.Is<Document>(d => d.Status == DocumentStatus.Completed),
            It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldSetStatusToProcessingDuringConversion()
    {
        var documentId = Guid.NewGuid();
        var document = new Document
        {
            Id = documentId,
            StoredFilePath = "uploads/test.docx",
            Status = DocumentStatus.Pending
        };
        var statusDuringProcessing = DocumentStatus.Pending;

        _documentRepositoryMock
            .Setup(x => x.GetByIdAsync(documentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(document);

        _documentRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<Document>(), It.IsAny<CancellationToken>()))
            .Callback<Document, CancellationToken>((d, _) =>
            {
                if (d.Status == DocumentStatus.Processing)
                    statusDuringProcessing = d.Status;
            })
            .Returns(Task.CompletedTask);

        _documentProcessingServiceMock
            .Setup(x => x.ConvertToPdfAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("uploads/test.pdf");

        await _sut.ExecuteAsync(documentId);

        statusDuringProcessing.Should().Be(DocumentStatus.Processing);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldThrowWhenDocumentNotFound()
    {
        var documentId = Guid.NewGuid();

        _documentRepositoryMock
            .Setup(x => x.GetByIdAsync(documentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Document?)null);

        var act = async () => await _sut.ExecuteAsync(documentId);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Document {documentId} not found");
    }
}
