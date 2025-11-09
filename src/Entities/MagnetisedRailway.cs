using Itmo.ObjectOrientedProgramming.Lab1.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class MagnetisedRailway : IRouteSegments
{
    public MagnetisedRailway(Duration distance, Force force)
    {
        Duration = distance;
        Force = force;
    }

    public Duration Duration { get; }

    private Force Force { get; }

    public ResultsCalculateTimeForSegment Simulate(Train train)
    {
        return train.CalculateTime(Duration.Amount, Force.Value);
    }
}