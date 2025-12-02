namespace UserDocumentProcessor.Application.DTOs;

public sealed record RegisterUserResponse(
    Guid UserId,
    string Status,
    string Message
);
