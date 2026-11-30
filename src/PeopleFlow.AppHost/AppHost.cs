var builder = DistributedApplication.CreateBuilder(args);

// Developer-managed SQL Server (LocalDB). No Docker required.
var db = builder.AddConnectionString("peopleflowdb");

var api = builder.AddDotnetProject("api", "../PeopleFlow.Api/PeopleFlow.Api.csproj")
    .WithReference(db);

builder.AddDotnetProject("worker", "../PeopleFlow.Worker/PeopleFlow.Worker.csproj")
    .WithReference(db)
    .WithReference(api);

builder.AddDotnetProject("web", "../PeopleFlow.Web/PeopleFlow.Web.csproj")
    .WithReference(api)
    .WithExternalHttpEndpoints();

builder.Build().Run();