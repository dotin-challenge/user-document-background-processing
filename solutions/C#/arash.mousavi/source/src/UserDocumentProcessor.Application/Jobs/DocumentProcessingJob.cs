using Microsoft.Extensions.Logging;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Domain.Enums;

namespace UserDocumentProcessor.Application.Jobs;

public sealed class DocumentProcessingJob
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IDocumentProcessingService _documentProcessingService;
    private readonly ILogger<DocumentProcessingJob> _logger;

    public DocumentProcessingJob(
        IDocumentRepository documentRepository,
        IDocumentProcessingService documentProcessingService,
        ILogger<DocumentProcessingJob> logger)
    {
        _documentRepository = documentRepository;
        _documentProcessingService = documentProcessingService;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid documentId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting document processing for {DocumentId}", documentId);

        var document = await _documentRepository.GetByIdAsync(documentId, cancellationToken);
        if (document is null)
        {
            _logger.LogWarning("Document {DocumentId} not found", documentId);
            throw new InvalidOperationException($"Document {documentId} not found");
        }

        document.Status = DocumentStatus.Processing;
        await _documentRepository.UpdateAsync(document, cancellationToken);

        var pdfPath = await _documentProcessingService.ConvertToPdfAsync(document.StoredFilePath, cancellationToken);

        document.PdfFilePath = pdfPath;
        document.Status = DocumentStatus.Completed;
        document.ProcessedAt = DateTime.UtcNow;
        await _documentRepository.UpdateAsync(document, cancellationToken);

        _logger.LogInformation("Document {DocumentId} processed successfully. PDF: {PdfPath}", documentId, pdfPath);
    }
}
