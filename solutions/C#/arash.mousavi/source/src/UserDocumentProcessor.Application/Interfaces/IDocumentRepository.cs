using UserDocumentProcessor.Domain.Entities;
using UserDocumentProcessor.Domain.Enums;

namespace UserDocumentProcessor.Application.Interfaces;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Document?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Document> AddAsync(Document document, CancellationToken cancellationToken = default);
    Task UpdateAsync(Document document, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Document>> GetStaleDocumentsAsync(DateTime threshold, CancellationToken cancellationToken = default);
    Task DeleteAsync(Document document, CancellationToken cancellationToken = default);
}
