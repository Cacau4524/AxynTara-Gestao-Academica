namespace Sprint3.DTOs;

public sealed record AuditEntryResponse(
    int Id,
    int ActorAccountId,
    string ActorRole,
    string Action,
    string Resource,
    int? TargetId,
    string TraceId,
    DateTime OccurredAtUtc);
