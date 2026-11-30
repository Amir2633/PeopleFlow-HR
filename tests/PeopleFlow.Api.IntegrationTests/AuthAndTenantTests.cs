using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PeopleFlow.Contracts.Identity;

namespace PeopleFlow.Api.IntegrationTests;

public class AuthAndTenantTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthAndTenantTests(CustomWebApplicationFactory factory) => _factory = factory;

    private HttpClient Client() => _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact]
    public async Task Health_ReturnsOk()
    {
        using var c = Client();
        var res = await c.GetAsync("/health", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task Me_Unauthenticated_Returns401()
    {
        using var c = Client();
        var res = await c.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Login_AsHr_MeAndAudit_Work()
    {
        using var c = Client();
        var login = await c.PostAsJsonAsync("/api/v1/auth/login?useCookies=true", new { email = "hr@demo.local", password = "DemoPass123!" }, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(login.IsSuccessStatusCode, $"login failed: {login.StatusCode}");

        var meRes = await c.GetAsync("/api/v1/me", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);
        var me = await meRes.Content.ReadFromJsonAsync<MeResponse>(cancellationToken: TestContext.Current.CancellationToken);
        Assert.NotNull(me);
        Assert.NotEqual(Guid.Empty, me!.UserId);
        Assert.Single(me.Memberships);

        var auditRes = await c.GetAsync("/api/v1/audit/events", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, auditRes.StatusCode);
    }

    [Fact]
    public async Task AuditEvents_Employee_Forbidden()
    {
        using var c = Client();
        var login = await c.PostAsJsonAsync("/api/v1/auth/login?useCookies=true", new { email = "employee1@demo.local", password = "DemoPass123!" }, cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(login.IsSuccessStatusCode, $"login failed: {login.StatusCode}");

        var auditRes = await c.GetAsync("/api/v1/audit/events", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, auditRes.StatusCode);
    }

    [Fact]
    public async Task AuditEvents_NoUpdateOrDeleteEndpoints()
    {
        using var c = Client();
        var put = await c.PutAsJsonAsync("/api/v1/audit/events/00000000-0000-0000-0000-000000000000", new { }, cancellationToken: TestContext.Current.CancellationToken);
        var del = await c.DeleteAsync("/api/v1/audit/events/00000000-0000-0000-0000-000000000000", TestContext.Current.CancellationToken);
        Assert.True(put.StatusCode == HttpStatusCode.NotFound || put.StatusCode == HttpStatusCode.MethodNotAllowed);
        Assert.True(del.StatusCode == HttpStatusCode.NotFound || del.StatusCode == HttpStatusCode.MethodNotAllowed);
    }
}