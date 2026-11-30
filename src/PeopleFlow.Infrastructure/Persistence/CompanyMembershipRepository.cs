using Microsoft.EntityFrameworkCore;
using PeopleFlow.Application.Abstractions;
using PeopleFlow.Domain.Identity;

namespace PeopleFlow.Infrastructure.Persistence;

public sealed class CompanyMembershipRepository : ICompanyMembershipRepository
{
    private readonly AppDbContext _db;
    public CompanyMembershipRepository(AppDbContext db) => _db = db;

    public Task<CompanyMembership?> GetActiveAsync(Guid userId, Guid companyId, CancellationToken ct = default) =>
        _db.CompanyMemberships.AsNoTracking().FirstOrDefaultAsync(m => m.UserId == userId && m.CompanyId == companyId && m.IsActive, ct);

    public async Task<IReadOnlyList<CompanyMembership>> ListByUserAsync(Guid userId, CancellationToken ct = default) =>
        await _db.CompanyMemberships.AsNoTracking().Where(m => m.UserId == userId).ToListAsync(ct);

    public Task AddAsync(CompanyMembership membership, CancellationToken ct = default)
    {
        _db.CompanyMemberships.Add(membership);
        return Task.CompletedTask;
    }
}