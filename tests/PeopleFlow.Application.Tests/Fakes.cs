using PeopleFlow.Application.Abstractions;
using PeopleFlow.Domain.Auditing;
using PeopleFlow.Domain.Companies;
using PeopleFlow.Domain.Identity;

namespace PeopleFlow.Application.Tests;

internal sealed class FakeCurrentUser : ICurrentUser
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public string? Email { get; set; } = "hr@demo.local";
    public string? DisplayName { get; set; } = "HR";
    public bool IsAuthenticated { get; set; } = true;
    public IReadOnlyCollection<string> Permissions { get; set; } = new[] { PeopleFlow.Contracts.Common.Permissions.CompaniesManage };
}

internal sealed class FakeTenantContext : ITenantContext
{
    public Guid? CompanyId { get; set; }
    public Guid? MembershipId { get; set; }
    public string? Role { get; set; }
    public bool IsResolved => CompanyId.HasValue;
}

internal sealed class InMemoryCompanyRepository : ICompanyRepository
{
    public List<Company> Companies { get; } = new();
    public Task<Company?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(Companies.FirstOrDefault(c => c.Id == id));
    public Task AddAsync(Company company, CancellationToken ct = default) { Companies.Add(company); return Task.CompletedTask; }
    public Task<IReadOnlyList<Company>> ListForUserAsync(Guid userId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Company>>(Companies.ToList());
}

internal sealed class InMemoryCompanyMembershipRepository : ICompanyMembershipRepository
{
    public List<CompanyMembership> Memberships { get; } = new();
    public Task<CompanyMembership?> GetActiveAsync(Guid userId, Guid companyId, CancellationToken ct = default) =>
        Task.FromResult(Memberships.FirstOrDefault(m => m.UserId == userId && m.CompanyId == companyId && m.IsActive));
    public Task<IReadOnlyList<CompanyMembership>> ListByUserAsync(Guid userId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<CompanyMembership>>(Memberships.Where(m => m.UserId == userId).ToList());
    public Task AddAsync(CompanyMembership membership, CancellationToken ct = default) { Memberships.Add(membership); return Task.CompletedTask; }
}

internal sealed class FakeAuditWriter : IAuditWriter
{
    public List<AuditEvent> Events { get; } = new();
    public Task WriteAsync(AuditEvent auditEvent, CancellationToken ct = default) { Events.Add(auditEvent); return Task.CompletedTask; }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }
    public Task<int> SaveChangesAsync(CancellationToken ct = default) { SaveCount++; return Task.FromResult(1); }
}

internal sealed class FakeClock : IClock
{
    public DateTime UtcNow => new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
}