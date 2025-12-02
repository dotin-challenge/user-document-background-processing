using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Application.Jobs;
using UserDocumentProcessor.Domain.Entities;
using UserDocumentProcessor.Domain.Enums;

namespace UserDocumentProcessor.Tests.Jobs;

public class CleanupJobTests
{
    private readonly Mock<IDocumentRepository> _documentRepositoryMock;
    private readonly Mock<IFileStorageService> _fileStorageServiceMock;
    private readonly Mock<ILogger<CleanupJob>> _loggerMock;
    private readonly CleanupJob _sut;

    public CleanupJobTests()
    {
        _documentRepositoryMock = new Mock<IDocumentRepository>();
        _fileStorageServiceMock = new Mock<IFileStorageService>();
        _loggerMock = new Mock<ILogger<CleanupJob>>();

        _sut = new CleanupJob(
            _documentRepositoryMock.Object,
            _fileStorageServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldDeletePendingStaleDocuments()
    {
        var staleDocuments = new List<Document>
        {
            new()
            {
                Id = Guid.NewGuid(),
                StoredFilePath = "uploads/stale1.docx",
                Status = DocumentStatus.Pending,
                UploadedAt = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                Id = Guid.NewGuid(),
                StoredFilePath = "uploads/stale2.docx",
                Status = DocumentStatus.Failed,
                UploadedAt = DateTime.UtcNow.AddDays(-2)
            }
        };

        _documentRepositoryMock
            .Setup(x => x.GetStaleDocumentsAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(staleDocuments);

        _fileStorageServiceMock
            .Setup(x => x.FileExists(It.IsAny<string>()))
            .Returns(true);

        await _sut.ExecuteAsync();

        _fileStorageServiceMock.Verify(x => x.DeleteFileAsync(
            It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Exactly(2));

        _documentRepositoryMock.Verify(x => x.DeleteAsync(
            It.IsAny<Document>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task ExecuteAsync_ShouldNotDeleteCompletedDocuments()
    {
        var documents = new List<Document>
        {
            new()
            {
                Id = Guid.NewGuid(),
                StoredFilePath = "uploads/completed.docx",
                Status = DocumentStatus.Completed,
                UploadedAt = DateTime.UtcNow.AddDays(-2)
            }
        };

        _documentRepositoryMock
            .Setup(x => x.GetStaleDocumentsAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(documents);

        await _sut.ExecuteAsync();

        _documentRepositoryMock.Verify(x => x.DeleteAsync(
            It.IsAny<Document>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldDeletePdfFileIfExists()
    {
        var documents = new List<Document>
        {
            new()
            {
                Id = Guid.NewGuid(),
                StoredFilePath = "uploads/doc.docx",
                PdfFilePath = "uploads/doc.pdf",
                Status = DocumentStatus.Failed,
                UploadedAt = DateTime.UtcNow.AddDays(-2)
            }
        };

        _documentRepositoryMock
            .Setup(x => x.GetStaleDocumentsAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(documents);

        _fileStorageServiceMock
            .Setup(x => x.FileExists(It.IsAny<string>()))
            .Returns(true);

        await _sut.ExecuteAsync();

        _fileStorageServiceMock.Verify(x => x.DeleteFileAsync(
            "uploads/doc.docx", It.IsAny<CancellationToken>()), Times.Once);

        _fileStorageServiceMock.Verify(x => x.DeleteFileAsync(
            "uploads/doc.pdf", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ShouldSkipNonExistentFiles()
    {
        var documents = new List<Document>
        {
            new()
            {
                Id = Guid.NewGuid(),
                StoredFilePath = "uploads/missing.docx",
                Status = DocumentStatus.Pending,
                UploadedAt = DateTime.UtcNow.AddDays(-2)
            }
        };

        _documentRepositoryMock
            .Setup(x => x.GetStaleDocumentsAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(documents);

        _fileStorageServiceMock
            .Setup(x => x.FileExists(It.IsAny<string>()))
            .Returns(false);

        await _sut.ExecuteAsync();

        _fileStorageServiceMock.Verify(x => x.DeleteFileAsync(
            It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);

        _documentRepositoryMock.Verify(x => x.DeleteAsync(
            It.IsAny<Document>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
