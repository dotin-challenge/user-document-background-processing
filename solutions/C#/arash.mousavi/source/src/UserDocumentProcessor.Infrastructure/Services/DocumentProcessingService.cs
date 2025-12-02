using Microsoft.Extensions.Logging;
using UserDocumentProcessor.Application.Interfaces;

namespace UserDocumentProcessor.Infrastructure.Services;

public sealed class DocumentProcessingService : IDocumentProcessingService
{
    private readonly ILogger<DocumentProcessingService> _logger;

    public DocumentProcessingService(ILogger<DocumentProcessingService> logger)
    {
        _logger = logger;
    }

    public async Task<string> ConvertToPdfAsync(string sourceFilePath, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Converting {SourceFile} to PDF", sourceFilePath);

        await Task.Delay(1000, cancellationToken);

        var directory = Path.GetDirectoryName(sourceFilePath) ?? string.Empty;
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourceFilePath);
        var pdfPath = Path.Combine(directory, $"{fileNameWithoutExtension}.pdf");

        await File.WriteAllTextAsync(pdfPath, $"Simulated PDF content from: {sourceFilePath}", cancellationToken);

        _logger.LogInformation("PDF created at {PdfPath}", pdfPath);
        return pdfPath;
    }
}
