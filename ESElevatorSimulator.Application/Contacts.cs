using ESElevatorSimulator.Domain;
namespace ESElevatorSimulator.Application;

public interface IElevatorRepository
{
    IReadOnlyCollection<Elevator> GetAll();
    Elevator? Get(Guid id);
}

public interface IElevatorDispatcher
{
    Elevator? SelectElevator(ElevatorRequest request, IReadOnlyCollection<Elevator> elevators);
}

public interface IElevatorSystem
{
    ElevatorRequest Dispatch(int pickupFloor, int destinationFloor, int passengerCount);
    void Tick();
    IReadOnlyCollection<ElevatorStatus> GetStatus();
}

public sealed record ElevatorStatus(
    Guid Id,
    string Name,
    ElevatorType Type,
    int CurrentFloor,
    ElevatorDirection Direction,
    ElevatorState State,
    int PassengerCount,
    int Capacity,
    IReadOnlyCollection<int> Stops);
