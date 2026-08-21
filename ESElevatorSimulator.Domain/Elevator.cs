namespace ESElevatorSimulator.Domain;

/// <summary>
/// Encapsulates elevator state and the invariants that must always hold.
/// </summary>
public abstract class Elevator
{
    private readonly SortedSet<int> _stops = [];

    protected Elevator(Guid id, string name, ElevatorType type, int minFloor, int maxFloor, int capacity, int initialFloor = 1)
    {
        if (minFloor > maxFloor) throw new ArgumentException("Minimum floor cannot exceed maximum floor.");
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        if (initialFloor < minFloor || initialFloor > maxFloor) throw new ArgumentOutOfRangeException(nameof(initialFloor));

        Id = id;
        Name = name;
        Type = type;
        MinFloor = minFloor;
        MaxFloor = maxFloor;
        Capacity = capacity;
        CurrentFloor = initialFloor;
    }

    public Guid Id { get; }
    public string Name { get; }
    public ElevatorType Type { get; }
    public int MinFloor { get; }
    public int MaxFloor { get; }
    public int Capacity { get; }
    public int CurrentFloor { get; private set; }
    public int PassengerCount { get; private set; }
    public ElevatorDirection Direction { get; private set; } = ElevatorDirection.Idle;
    public ElevatorState State { get; private set; } = ElevatorState.Idle;
    public IReadOnlyCollection<int> Stops => _stops;

    public void AddStop(int floor)
    {
        ValidateFloor(floor);
        if (State == ElevatorState.OutOfService) throw new InvalidOperationException("Elevator is out of service.");
        _stops.Add(floor);
        UpdateDirection();
    }

    public void Board(int passengers)
    {
        if (passengers <= 0) throw new ArgumentOutOfRangeException(nameof(passengers));
        if (PassengerCount + passengers > Capacity)
            throw new InvalidOperationException($"Capacity exceeded. Available capacity: {Capacity - PassengerCount}.");
        PassengerCount += passengers;
        State = ElevatorState.Loading;
    }

    public int Disembark(int passengers)
    {
        if (passengers <= 0) throw new ArgumentOutOfRangeException(nameof(passengers));
        var removed = Math.Min(passengers, PassengerCount);
        PassengerCount -= removed;
        return removed;
    }

    public void Tick()
    {
        if (State == ElevatorState.OutOfService) return;

        if (_stops.Remove(CurrentFloor))
        {
            Disembark(PassengerCount);
            State = ElevatorState.Loading;
            UpdateDirection();
            if (_stops.Count == 0)
            {
                Direction = ElevatorDirection.Idle;
                State = ElevatorState.Idle;
                return;
            }
        }

        var next = Direction == ElevatorDirection.Up
            ? CurrentFloor + 1
            : Direction == ElevatorDirection.Down
                ? CurrentFloor - 1
                : FindNearestStop();

        if (next < MinFloor || next > MaxFloor)
        {
            Direction = ElevatorDirection.Idle;
            State = ElevatorState.Idle;
            return;
        }

        CurrentFloor = next;
        State = ElevatorState.Moving;
        UpdateDirection();
    }

    public void SetOutOfService(bool outOfService)
    {
        State = outOfService ? ElevatorState.OutOfService : ElevatorState.Idle;
        if (outOfService) Direction = ElevatorDirection.Idle;
    }

    private int FindNearestStop() =>
        _stops.OrderBy(f => Math.Abs(f - CurrentFloor)).FirstOrDefault(CurrentFloor);

    private void UpdateDirection()
    {
        if (_stops.Count == 0)
        {
            Direction = ElevatorDirection.Idle;
            if (State != ElevatorState.Loading) State = ElevatorState.Idle;
            return;
        }

        var target = _stops.OrderBy(f => Math.Abs(f - CurrentFloor)).First();
        Direction = target > CurrentFloor ? ElevatorDirection.Up :
                    target < CurrentFloor ? ElevatorDirection.Down :
                    ElevatorDirection.Idle;
    }

    private void ValidateFloor(int floor)
    {
        if (floor < MinFloor || floor > MaxFloor)
            throw new ArgumentOutOfRangeException(nameof(floor), $"Floor must be between {MinFloor} and {MaxFloor}.");
    }
}

public sealed class PassengerElevator : Elevator
{
    public PassengerElevator(Guid id, string name, int minFloor, int maxFloor, int capacity, int initialFloor = 1)
        : base(id, name, ElevatorType.Passenger, minFloor, maxFloor, capacity, initialFloor) { }
}

public sealed class HighSpeedElevator : Elevator
{
    public HighSpeedElevator(Guid id, string name, int minFloor, int maxFloor, int capacity, int initialFloor = 1)
        : base(id, name, ElevatorType.HighSpeed, minFloor, maxFloor, capacity, initialFloor) { }
}

public sealed class GlassElevator : Elevator
{
    public GlassElevator(Guid id, string name, int minFloor, int maxFloor, int capacity, int initialFloor = 1)
        : base(id, name, ElevatorType.Glass, minFloor, maxFloor, capacity, initialFloor) { }
}

public sealed class FreightElevator : Elevator
{
    public FreightElevator(Guid id, string name, int minFloor, int maxFloor, int capacity, int initialFloor = 1)
        : base(id, name, ElevatorType.Freight, minFloor, maxFloor, capacity, initialFloor) { }
}
