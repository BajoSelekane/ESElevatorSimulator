using ESElevatorSimulator.Domain;
using ESElevatorSimulator.Application;

namespace ESElevatorSimulator.Application;

public sealed class ElevatorSystem : IElevatorSystem
{
    private readonly IElevatorRepository _repository;
    private readonly IElevatorDispatcher _dispatcher;
    private readonly object _sync = new();

    public ElevatorSystem(IElevatorRepository repository, IElevatorDispatcher dispatcher)
    {
        _repository = repository;
        _dispatcher = dispatcher;
    }

    public ElevatorRequest Dispatch(int pickupFloor, int destinationFloor, int passengerCount)
    {
        if (passengerCount <= 0) throw new ArgumentOutOfRangeException(nameof(passengerCount));
        if (pickupFloor == destinationFloor) throw new ArgumentException("Pickup and destination floors must differ.");

        var elevators = _repository.GetAll();
        var request = new ElevatorRequest(Guid.NewGuid(), pickupFloor, destinationFloor, passengerCount, DateTimeOffset.UtcNow);
        var elevator = _dispatcher.SelectElevator(request, elevators)
            ?? throw new InvalidOperationException("No available elevator has enough capacity.");

        lock (_sync)
        {
            elevator.AddStop(pickupFloor);
            elevator.AddStop(destinationFloor);
        }

        return request;
    }

    public void Tick()
    {
        lock (_sync)
        {
            foreach (var elevator in _repository.GetAll())
                elevator.Tick();
        }
    }

    public IReadOnlyCollection<ElevatorStatus> GetStatus()
    {
        lock (_sync)
        {
            return _repository.GetAll()
                .Select(e => new ElevatorStatus(
                    e.Id, e.Name, e.Type, e.CurrentFloor, e.Direction, e.State,
                    e.PassengerCount, e.Capacity, e.Stops.ToArray()))
                .ToArray();
        }
    }
}
