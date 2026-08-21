var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.ESElevatorSimulator_Api>("elevator-api")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.ESElevatorSimulator_Console>("elevator-console")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
