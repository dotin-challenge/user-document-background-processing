using System.ComponentModel.DataAnnotations;

namespace UserDocumentProcessor.Application.DTOs;

public sealed record RegisterUserRequest(
    [Required] string Name,
    [Required] [EmailAddress] string Email
);
