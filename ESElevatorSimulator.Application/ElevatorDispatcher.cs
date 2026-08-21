using ESElevatorSimulator.Domain;

namespace ESElevatorSimulator.Application;

/// <summary>
/// Nearest-available dispatch. Directional alignment 
///  score is applied to prefer elevators that are moving toward the pickup floor is preferred/chosen.
/// </summary>
public sealed class NearestElevatorDispatcher : IElevatorDispatcher
{
    public Elevator? SelectElevator(ElevatorRequest request, IReadOnlyCollection<Elevator> elevators)
    {
        return elevators
            .Where(e => e.State != ElevatorState.OutOfService)
            .Where(e => e.Capacity - e.PassengerCount >= request.PassengerCount)
            .OrderBy(e => Score(e, request))
            .ThenBy(e => e.Id)
            .FirstOrDefault();
    }

    private static double Score(Elevator elevator, ElevatorRequest request)
    {
        var distance = Math.Abs(elevator.CurrentFloor - request.PickupFloor);
        var directionPenalty = elevator.Direction switch
        {
            ElevatorDirection.Idle => 0,
            ElevatorDirection.Up when request.PickupFloor >= elevator.CurrentFloor => -1.5,
            ElevatorDirection.Down when request.PickupFloor <= elevator.CurrentFloor => -1.5,
            _ => 2.5
        };

        var loadPenalty = elevator.Capacity == 0
            ? double.MaxValue
            : (double)elevator.PassengerCount / elevator.Capacity * 3;

        return distance + directionPenalty + loadPenalty + elevator.Stops.Count * 0.75;
    }
}
