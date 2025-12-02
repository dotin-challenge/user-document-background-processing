using Microsoft.Extensions.Logging;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Domain.Enums;

namespace UserDocumentProcessor.Application.Jobs;

public sealed class CleanupJob
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<CleanupJob> _logger;
    private static readonly TimeSpan StaleThreshold = TimeSpan.FromHours(24);

    public CleanupJob(
        IDocumentRepository documentRepository,
        IFileStorageService fileStorageService,
        ILogger<CleanupJob> logger)
    {
        _documentRepository = documentRepository;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting nightly cleanup job");

        var threshold = DateTime.UtcNow.Subtract(StaleThreshold);
        var staleDocuments = await _documentRepository.GetStaleDocumentsAsync(threshold, cancellationToken);

        var deletedCount = 0;
        foreach (var document in staleDocuments)
        {
            if (document.Status is DocumentStatus.Pending or DocumentStatus.Failed)
            {
                _logger.LogInformation("Cleaning up stale document {DocumentId}", document.Id);

                if (_fileStorageService.FileExists(document.StoredFilePath))
                {
                    await _fileStorageService.DeleteFileAsync(document.StoredFilePath, cancellationToken);
                }

                if (document.PdfFilePath is not null && _fileStorageService.FileExists(document.PdfFilePath))
                {
                    await _fileStorageService.DeleteFileAsync(document.PdfFilePath, cancellationToken);
                }

                await _documentRepository.DeleteAsync(document, cancellationToken);
                deletedCount++;
            }
        }

        _logger.LogInformation("Cleanup job completed. Deleted {Count} stale documents", deletedCount);
    }
}
