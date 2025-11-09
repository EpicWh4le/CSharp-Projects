using Itmo.ObjectOrientedProgramming.Lab1.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Station : IRouteSegments
{
    public Station(Duration timeNeeded, SpeedLimit speedLimit)
    {
        Duration = timeNeeded;
        SpeedLimit = speedLimit;
    }

    public Duration Duration { get; }

    public SpeedLimit SpeedLimit { get; }

    public ResultsCalculateTimeForSegment Simulate(Train train)
    {
        return train.TimeAtStation(Duration.Amount, SpeedLimit.Limit);
    }
}