using ESElevatorSimulator.Application;
using ESElevatorSimulator.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ESElevatorSimulator.Api.Health;

public sealed class SimulationHealthCheck(IElevatorSystem system) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var elevators = system.GetStatus();
        if (elevators.Count == 0)
            return Task.FromResult(HealthCheckResult.Unhealthy("No elevators are registered."));

        var available = elevators.Count(e => e.State != ElevatorState.OutOfService);
        if (available == 0)
            return Task.FromResult(HealthCheckResult.Degraded("All elevators are currently out of service."));

        return Task.FromResult(HealthCheckResult.Healthy($"Simulation operational: {available}/{elevators.Count} elevators available."));
    }
}
