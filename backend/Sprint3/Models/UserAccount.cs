namespace Sprint3.Models;

public sealed class UserAccount
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string Role { get; set; }
    public int? ProfessorId { get; set; }
    public Professor? Professor { get; set; }
    public bool IsActive { get; set; } = true;
    public int SessionVersion { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
