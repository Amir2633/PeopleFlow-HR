using PeopleFlow.Application.Abstractions;
using PeopleFlow.Contracts.Common;
using PeopleFlow.Contracts.Companies;
using PeopleFlow.Domain.Auditing;
using PeopleFlow.Domain.Companies;

namespace PeopleFlow.Application.Companies;

public sealed record CreateCompanyCommand(string Name, string? CountryCode, string? TimeZoneId, string? DefaultCulture);

public sealed class CreateCompanyUseCase
{
    private readonly ICurrentUser _currentUser;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyRepository _companies;
    private readonly IAuditWriter _audit;
    private readonly IUnitOfWork _uow;
    private readonly IClock _clock;

    public CreateCompanyUseCase(ICurrentUser currentUser, ITenantContext tenantContext, ICompanyRepository companies, IAuditWriter audit, IUnitOfWork uow, IClock clock)
    {
        _currentUser = currentUser;
        _tenantContext = tenantContext;
        _companies = companies;
        _audit = audit;
        _uow = uow;
        _clock = clock;
    }

    public async Task<CompanyResponse> ExecuteAsync(CreateCompanyCommand command, CancellationToken ct = default)
    {
        if (!_currentUser.IsAuthenticated) throw new UnauthorizedAccessException();
        if (!_currentUser.Permissions.Contains(Permissions.CompaniesManage)) throw new UnauthorizedAccessException();

        var company = new Company(command.Name, command.CountryCode ?? "SA", command.TimeZoneId ?? "Asia/Riyadh", command.DefaultCulture ?? "ar");
        await _companies.AddAsync(company, ct);

        var audit = new AuditEvent(
            company.Id,
            _currentUser.UserId,
            string.Join(",", _currentUser.Permissions),
            "Company.Created",
            "Company",
            company.Id,
            reason: "Company created",
            correlationId: null);
        audit.AddDetail("Name", null, company.Name);
        await _audit.WriteAsync(audit, ct);

        await _uow.SaveChangesAsync(ct);

        return new CompanyResponse(company.Id, company.Name, company.LegalName, company.CountryCode,
            company.TimeZoneId, company.DefaultCulture, company.Status.ToString(), company.CreatedAtUtc);
    }
}