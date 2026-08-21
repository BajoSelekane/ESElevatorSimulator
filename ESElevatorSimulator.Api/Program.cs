using ESElevatorSimulator.Api.Health;
using ESElevatorSimulator.Application;
using ESElevatorSimulator.Infrastructure;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddElevatorInfrastructure(30, 4);
builder.Services.AddSingleton<SimulationHealthCheck>();
builder.Services.AddHealthChecks().AddCheck<SimulationHealthCheck>("elevator-simulation", HealthStatus.Unhealthy, ["ready"]);

var app = builder.Build();
app.MapDefaultEndpoints();
app.MapGet("/", () => Results.Ok(new { service = "ESElevator Simulation API", status = "running" }));
app.MapGet("/api/elevators", (IElevatorSystem system) => Results.Ok(system.GetStatus()));
app.MapPost("/api/elevators/dispatch", (DispatchRequest request, IElevatorSystem system) =>
{
    try
    {
        var result = system.Dispatch(request.PickupFloor, request.DestinationFloor, request.PassengerCount);
        return Results.Accepted("/api/elevators", result);
    }
    catch (ArgumentException ex) { return Results.BadRequest(new { error = ex.Message }); }
    catch (InvalidOperationException ex) { return Results.Conflict(new { error = ex.Message }); }
});
app.Run();

public sealed record DispatchRequest(int PickupFloor, int DestinationFloor, int PassengerCount);
