var builder = DistributedApplication.CreateBuilder(args);

// SQL Server: use a container when Docker is available (e.g., GitHub Codespaces),
// otherwise use the developer-managed LocalDB connection string (Windows dev).
IResourceBuilder<IResourceWithConnectionString> db;
if (string.Equals(Environment.GetEnvironmentVariable("ASPIRE_USE_SQL_CONTAINER"), "true", StringComparison.OrdinalIgnoreCase))
{
    var sql = builder.AddSqlServer("sql")
        .WithDataVolume("peopleflow-sql-data");
    db = sql.AddDatabase("peopleflowdb");
}
else
{
    db = builder.AddConnectionString("peopleflowdb");
}

var api = builder.AddDotnetProject("api", "../PeopleFlow.Api/PeopleFlow.Api.csproj")
    .WithReference(db);

builder.AddDotnetProject("worker", "../PeopleFlow.Worker/PeopleFlow.Worker.csproj")
    .WithReference(db)
    .WithReference(api);

builder.AddDotnetProject("web", "../PeopleFlow.Web/PeopleFlow.Web.csproj")
    .WithReference(api)
    .WithExternalHttpEndpoints();

builder.Build().Run();