var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder
    .AddPostgres("postgres");

var database = postgres.AddDatabase("prg3");

builder
    .AddProject<Projects.Restaurant_WebApi>("restaurant-webapi")
    .WithReference(database) // Inject PostgreSQL connection
    .WaitFor(database);

builder.Build().Run();
