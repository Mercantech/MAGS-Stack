var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var magsstackDb = postgres.AddDatabase("magsstack");

var api = builder.AddProject<Projects.MAGS_Stack_Api>("api")
    .WithReference(magsstackDb)
    .WaitFor(postgres)
    .WithHttpHealthCheck("/alive");

builder.AddProject<Projects.MAGS_Stack_Web>("web")
    .WithExternalHttpEndpoints()
    .WithReference(api)
    .WaitFor(api)
    .WithHttpHealthCheck("/alive");

builder.Build().Run();
