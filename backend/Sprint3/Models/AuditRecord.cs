namespace Sprint3.Models;

public sealed class AuditRecord
{
    public int Id { get; set; }
    public int ActorAccountId { get; set; }
    public required string ActorRole { get; set; }
    public required string Action { get; set; }
    public required string Resource { get; set; }
    public int? TargetId { get; set; }
    public required string TraceId { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
}
