using Microsoft.EntityFrameworkCore;
using PeopleFlow.Application.Abstractions;
using PeopleFlow.Domain.Companies;

namespace PeopleFlow.Infrastructure.Persistence;

public sealed class CompanyRepository : ICompanyRepository
{
    private readonly AppDbContext _db;
    public CompanyRepository(AppDbContext db) => _db = db;

    public Task<Company?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task AddAsync(Company company, CancellationToken ct = default)
    {
        _db.Companies.Add(company);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Company>> ListForUserAsync(Guid userId, CancellationToken ct = default)
    {
        var companyIds = await _db.CompanyMemberships.AsNoTracking()
            .Where(m => m.UserId == userId && m.IsActive)
            .Select(m => m.CompanyId)
            .ToListAsync(ct);
        return await _db.Companies.AsNoTracking().Where(c => companyIds.Contains(c.Id)).ToListAsync(ct);
    }
}