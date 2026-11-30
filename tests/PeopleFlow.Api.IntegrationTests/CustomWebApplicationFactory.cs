using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PeopleFlow.Infrastructure.Persistence;

namespace PeopleFlow.Api.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public string DatabaseName { get; } = $"PeopleFlowTest_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            var dbConn = Environment.GetEnvironmentVariable("TEST_DB_CONNECTION_STRING")
                ?? $"Server=(localdb)\\MSSQLLocalDB;Database={DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:peopleflowdb"] = dbConn,
                ["Seed:DefaultPassword"] = "DemoPass123!"
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        // Best-effort cleanup of the test database (LocalDB only).
        try
        {
            if (Environment.GetEnvironmentVariable("TEST_DB_CONNECTION_STRING") is null)
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection($"Server=(localdb)\\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True");
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{DatabaseName}];";
                cmd.ExecuteNonQuery();
            }
        }
        catch { /* ignore cleanup failures */ }
    }
}