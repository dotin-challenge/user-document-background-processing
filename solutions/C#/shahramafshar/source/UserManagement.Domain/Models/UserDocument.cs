using UserManagement.Domain.Enums;

namespace UserManagement.Domain.Models;

public class UserDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string OriginalFilePath { get; set; } = default!;
    public string? PdfFilePath { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Uploaded;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public string? LastError { get; set; }


}
