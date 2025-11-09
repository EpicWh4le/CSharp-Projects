using Itmo.ObjectOrientedProgramming.Lab1.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class RegularRailway : IRouteSegments
{
    public RegularRailway(Duration distance)
    {
        Duration = distance;
    }

    public Duration Duration { get; }

    public ResultsCalculateTimeForSegment Simulate(Train train)
    {
        return train.CalculateTime(Duration.Amount, 0);
    }
}