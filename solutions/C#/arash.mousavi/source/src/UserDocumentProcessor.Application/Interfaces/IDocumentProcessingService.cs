namespace UserDocumentProcessor.Application.Interfaces;

public interface IDocumentProcessingService
{
    Task<string> ConvertToPdfAsync(string sourceFilePath, CancellationToken cancellationToken = default);
}
