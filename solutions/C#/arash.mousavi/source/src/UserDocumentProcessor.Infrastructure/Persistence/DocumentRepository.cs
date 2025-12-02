using Microsoft.EntityFrameworkCore;
using UserDocumentProcessor.Application.Interfaces;
using UserDocumentProcessor.Domain.Entities;
using UserDocumentProcessor.Domain.Enums;

namespace UserDocumentProcessor.Infrastructure.Persistence;

public sealed class DocumentRepository : IDocumentRepository
{
    private readonly ApplicationDbContext _context;

    public DocumentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<Document?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);
    }

    public async Task<Document> AddAsync(Document document, CancellationToken cancellationToken = default)
    {
        await _context.Documents.AddAsync(document, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return document;
    }

    public async Task UpdateAsync(Document document, CancellationToken cancellationToken = default)
    {
        _context.Documents.Update(document);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Document>> GetStaleDocumentsAsync(DateTime threshold, CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .Where(d => d.UploadedAt < threshold &&
                        (d.Status == DocumentStatus.Pending || d.Status == DocumentStatus.Failed))
            .ToListAsync(cancellationToken);
    }

    public async Task DeleteAsync(Document document, CancellationToken cancellationToken = default)
    {
        _context.Documents.Remove(document);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
