namespace ESElevatorSimulator.Domain;

public sealed record ElevatorRequest(
    Guid Id,
    int PickupFloor,
    int DestinationFloor,
    int PassengerCount,
    DateTimeOffset RequestedAt);
