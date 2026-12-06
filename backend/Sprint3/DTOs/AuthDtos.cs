using System.ComponentModel.DataAnnotations;
using Sprint3.Validation;

namespace Sprint3.DTOs;

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

public sealed class CreateProfessorAccountRequest
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 12)]
    public string Password { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ProfessorId { get; set; }
}

public sealed class ResetProfessorPasswordRequest
{
    [Required, StringLength(128, MinimumLength = 12)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class SetProfessorAccountStatusRequest
{
    [Required]
    public bool? IsActive { get; set; }
}

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAtUtc, string Role);
public sealed record AccountResponse(int Id, string Email, string Role, int? ProfessorId);
public sealed record ProfessorAccountResponse(int Id, int ProfessorId, string ProfessorName, string Email, bool IsActive);
