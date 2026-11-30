using PeopleFlow.Domain.Auditing;

namespace PeopleFlow.Application.Abstractions;

public interface IAuditWriter
{
    Task WriteAsync(AuditEvent auditEvent, CancellationToken cancellationToken = default);
}

public interface IClock
{
    DateTime UtcNow { get; }
}

public interface ICompanyRepository
{
    Task<PeopleFlow.Domain.Companies.Company?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(PeopleFlow.Domain.Companies.Company company, CancellationToken ct = default);
    Task<IReadOnlyList<PeopleFlow.Domain.Companies.Company>> ListForUserAsync(Guid userId, CancellationToken ct = default);
}

public interface ICompanyMembershipRepository
{
    Task<PeopleFlow.Domain.Identity.CompanyMembership?> GetActiveAsync(Guid userId, Guid companyId, CancellationToken ct = default);
    Task<IReadOnlyList<PeopleFlow.Domain.Identity.CompanyMembership>> ListByUserAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(PeopleFlow.Domain.Identity.CompanyMembership membership, CancellationToken ct = default);
}

public interface IAuditRepository
{
    Task<IReadOnlyList<PeopleFlow.Domain.Auditing.AuditEvent>> ListByCompanyAsync(Guid companyId, int page, int pageSize, CancellationToken ct = default);
    Task AddAsync(PeopleFlow.Domain.Auditing.AuditEvent auditEvent, CancellationToken ct = default);
}