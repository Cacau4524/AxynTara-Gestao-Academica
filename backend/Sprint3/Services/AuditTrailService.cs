using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Services;

public sealed record AuditMutation(
    int ActorAccountId,
    string ActorRole,
    string Action,
    string Resource,
    int? TargetId,
    string TraceId);

public interface IAuditTrailService
{
    Task RecordMutationAsync(AuditMutation mutation, CancellationToken cancellationToken);
    Task<IReadOnlyList<AuditEntryResponse>> GetRecentAsync(int take, CancellationToken cancellationToken);
}

public sealed class AuditTrailService(ApplicationDbContext database) : IAuditTrailService
{
    public async Task RecordMutationAsync(AuditMutation mutation, CancellationToken cancellationToken)
    {
        database.AuditRecords.Add(new AuditRecord
        {
            ActorAccountId = mutation.ActorAccountId,
            ActorRole = mutation.ActorRole,
            Action = mutation.Action,
            Resource = mutation.Resource,
            TargetId = mutation.TargetId,
            TraceId = mutation.TraceId,
            OccurredAtUtc = DateTime.UtcNow
        });

        await database.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditEntryResponse>> GetRecentAsync(int take, CancellationToken cancellationToken)
    {
        var entries = await database.AuditRecords
            .AsNoTracking()
            .OrderByDescending(entry => entry.OccurredAtUtc)
            .ThenByDescending(entry => entry.Id)
            .Take(Math.Clamp(take, 1, 200))
            .Select(entry => new
            {
                entry.Id,
                entry.ActorAccountId,
                entry.ActorRole,
                entry.Action,
                entry.Resource,
                entry.TargetId,
                entry.TraceId,
                entry.OccurredAtUtc
            })
            .ToArrayAsync(cancellationToken);

        return entries.Select(entry => new AuditEntryResponse(
            entry.Id,
            entry.ActorAccountId,
            entry.ActorRole,
            entry.Action,
            entry.Resource,
            entry.TargetId,
            entry.TraceId,
            DateTime.SpecifyKind(entry.OccurredAtUtc, DateTimeKind.Utc)))
            .ToArray();
    }
}
