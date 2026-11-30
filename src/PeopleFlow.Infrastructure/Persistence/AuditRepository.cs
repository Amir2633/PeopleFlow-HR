using Microsoft.EntityFrameworkCore;
using PeopleFlow.Application.Abstractions;
using PeopleFlow.Domain.Auditing;

namespace PeopleFlow.Infrastructure.Persistence;

public sealed class AuditRepository : IAuditRepository
{
    private readonly AppDbContext _db;
    public AuditRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<AuditEvent>> ListByCompanyAsync(Guid companyId, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);
        return await _db.AuditEvents.AsNoTracking()
            .Where(a => a.CompanyId == companyId)
            .Include(a => a.Details)
            .OrderByDescending(a => a.OccurredAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public Task AddAsync(AuditEvent auditEvent, CancellationToken ct = default)
    {
        _db.AuditEvents.Add(auditEvent);
        return Task.CompletedTask;
    }
}