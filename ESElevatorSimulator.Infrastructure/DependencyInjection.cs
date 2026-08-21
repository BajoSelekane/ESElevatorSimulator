using ESElevatorSimulator.Application;
using Microsoft.Extensions.DependencyInjection;

namespace ESElevatorSimulator.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddElevatorInfrastructure(this IServiceCollection services, int floors, int elevators)
    {
        services.AddSingleton<IElevatorRepository>(_ => new InMemoryElevatorRepository(floors, elevators));
        services.AddSingleton<IElevatorDispatcher, NearestElevatorDispatcher>();
        services.AddSingleton<IElevatorSystem, ElevatorSystem>();
        return services;
    }
}
