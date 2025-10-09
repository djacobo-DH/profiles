using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);
var postgresPassword = builder.AddParameter(
    name: "postgres-password",
    value: Environment.GetEnvironmentVariable("PG_PASSWORD") ?? "1234",
    secret: true
);

// Integración de PostgreSQL
var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithPgAdmin()
    .WithHostPort(5432);

var postgresdb = postgres.AddDatabase("postgresdb");

// ✅ Usa el espacio de nombres correcto con mayúscula: Projects
var apiService = builder.AddProject<Projects.profilesAspire_ApiService>("apiservice")
    .WithExternalHttpEndpoints()
    .WithReference(postgresdb);

builder.AddProject<Projects.profilesAspire_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService);

builder.AddNpmApp("AngularFrontend", "../profile-client")
    .WithReference(apiService) // conecta el frontend al backend
    .WithHttpEndpoint(env: "Development")
    .WithExternalHttpEndpoints();

builder.Build().Run();