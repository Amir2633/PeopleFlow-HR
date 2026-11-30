using PeopleFlow.Application.Companies;
using PeopleFlow.Contracts.Companies;

namespace PeopleFlow.Application.Tests;

public class CreateCompanyTests
{
    [Fact]
    public async Task ExecuteAsync_CreatesCompanyAndAudit()
    {
        var user = new FakeCurrentUser();
        var tenant = new FakeTenantContext();
        var companies = new InMemoryCompanyRepository();
        var memberships = new InMemoryCompanyMembershipRepository();
        var audit = new FakeAuditWriter();
        var uow = new FakeUnitOfWork();
        var clock = new FakeClock();

        var useCase = new CreateCompanyUseCase(user, tenant, companies, audit, uow, clock);
        var result = await useCase.ExecuteAsync(new CreateCompanyCommand("Acme", "SA", "Asia/Riyadh", "ar"), TestContext.Current.CancellationToken);

        Assert.Equal("Acme", result.Name);
        Assert.Single(companies.Companies);
        Assert.Single(audit.Events);
        Assert.Equal("Company.Created", audit.Events[0].ActionType);
        Assert.Equal(1, uow.SaveCount);
    }

    [Fact]
    public async Task ExecuteAsync_Unauthenticated_Throws()
    {
        var user = new FakeCurrentUser { IsAuthenticated = false };
        var useCase = new CreateCompanyUseCase(user, new FakeTenantContext(), new InMemoryCompanyRepository(), new FakeAuditWriter(), new FakeUnitOfWork(), new FakeClock());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => useCase.ExecuteAsync(new CreateCompanyCommand("Acme", null, null, null), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ExecuteAsync_WithoutPermission_Throws()
    {
        var user = new FakeCurrentUser { Permissions = Array.Empty<string>() };
        var useCase = new CreateCompanyUseCase(user, new FakeTenantContext(), new InMemoryCompanyRepository(), new FakeAuditWriter(), new FakeUnitOfWork(), new FakeClock());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => useCase.ExecuteAsync(new CreateCompanyCommand("Acme", null, null, null), TestContext.Current.CancellationToken));
    }
}