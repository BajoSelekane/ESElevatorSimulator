using ESElevatorSimulator.Application;
using ESElevatorSimulator.Domain;


namespace ESElevatorSimulator.Infrastructure;

public sealed class InMemoryElevatorRepository : IElevatorRepository
{
    private readonly IReadOnlyCollection<Elevator> _elevators;

    public InMemoryElevatorRepository(int floors, int elevatorCount)
    {
        if (floors < 2) throw new ArgumentOutOfRangeException(nameof(floors));
        if (elevatorCount < 1) throw new ArgumentOutOfRangeException(nameof(elevatorCount));

        var list = new List<Elevator>();
        for (var i = 1; i <= elevatorCount; i++)
        {
            var type = i == 2 ? ElevatorType.HighSpeed : ElevatorType.Passenger;
            list.Add(type == ElevatorType.HighSpeed
                ? new HighSpeedElevator(Guid.NewGuid(), $"E{i:00}", 1, floors, 18)
                : new PassengerElevator(Guid.NewGuid(), $"E{i:00}", 1, floors, 12));
        }

        _elevators = list;
    }

    public IReadOnlyCollection<Elevator> GetAll() => _elevators;
    public Elevator? Get(Guid id) => _elevators.FirstOrDefault(e => e.Id == id);
}
