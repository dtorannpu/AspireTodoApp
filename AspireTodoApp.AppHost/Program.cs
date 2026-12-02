var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin();
var postgresdb = postgres.AddDatabase("postgresdb");

var cache = builder.AddRedis("cache");

var apiService = builder.AddDotnetProject("apiservice", "../AspireTodoApp.ApiService/AspireTodoApp.ApiService.csproj")
    .WithReference(postgresdb)
    .WaitFor(postgresdb);

builder.AddDotnetProject("webfrontend", "../AspireTodoApp.Web/AspireTodoApp.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.AddDotnetProject("migrations", "../AspireTodoApp.MigrationService/AspireTodoApp.MigrationService.csproj")
    .WithReference(postgresdb)
    .WaitFor(postgresdb);

builder.Build().Run();