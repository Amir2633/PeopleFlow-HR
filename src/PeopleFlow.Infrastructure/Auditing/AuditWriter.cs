using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PeopleFlow.Application.Abstractions;
using PeopleFlow.Domain.Auditing;
using PeopleFlow.Domain.Shared;
using PeopleFlow.Infrastructure.Persistence;

namespace PeopleFlow.Infrastructure.Auditing;

public sealed class AuditWriter : IAuditWriter
{
    private readonly AppDbContext _db;

    public AuditWriter(AppDbContext db) => _db = db;

    public Task WriteAsync(AuditEvent auditEvent, CancellationToken cancellationToken = default)
    {
        // Hash chain: compute a simple tamper-evident hash over the event payload.
        var previous = _db.AuditEvents.AsNoTracking()
            .Where(a => a.CompanyId == auditEvent.CompanyId)
            .OrderByDescending(a => a.OccurredAtUtc)
            .Select(a => a.EventHash)
            .FirstOrDefault();

        var payload = $"{auditEvent.CompanyId}|{auditEvent.ActorUserId}|{auditEvent.ActionType}|{auditEvent.EntityType}|{auditEvent.EntityId}|{auditEvent.OccurredAtUtc:O}|{previous}";
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        auditEvent.SetHashes(previous, hash);

        _db.AuditEvents.Add(auditEvent);

        // Durable delivery record for a protected archive (processed by the worker later).
        var outbox = new OutboxMessage(auditEvent.CompanyId, "Audit.Archive", $"{{\"auditEventId\":\"{auditEvent.Id}\"}}");
        _db.OutboxMessages.Add(outbox);

        return Task.CompletedTask;
    }
}