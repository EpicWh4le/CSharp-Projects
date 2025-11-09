using Itmo.ObjectOrientedProgramming.Lab1.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Route
{
    public Route(ICollection<IRouteSegments> segments, double finalSpeedLimit)
    {
        _segments = segments;
        FinalSpeedLimit = new SpeedLimit(finalSpeedLimit);
    }

    private readonly ICollection<IRouteSegments> _segments;

    private int _pathSegmentsCount;

    private SpeedLimit FinalSpeedLimit { get; }

    public ResultForRoute SuccessRunRoute(Train train)
    {
        ResultsCalculateTimeForSegment result;

        foreach (IRouteSegments segment in _segments)
        {
            result = segment.Simulate(train);
            ++_pathSegmentsCount;

            ResultForRoute? finalResult = result switch
            {
                ResultsCalculateTimeForSegment.ExceedingSpeedLimit exceedingSpeedLimit
                    => new ResultForRoute.ExceedingSpeedLimit(),

                ResultsCalculateTimeForSegment.ExceedingStationSpeedLimit exceedingStationSpeedLimit
                    => new ResultForRoute.ExceedingStationSpeedLimit(_pathSegmentsCount),

                ResultsCalculateTimeForSegment.NonPositiveVelocity nonPositiveVelocity
                    => new ResultForRoute.NonPositiveVelocity(_pathSegmentsCount),

                ResultsCalculateTimeForSegment.OverloadForce overloadForce
                    => new ResultForRoute.OverloadForce(),

                ResultsCalculateTimeForSegment.SuccessSimulate successSimulate
                    => null,
                _ => throw new Exception("Unexpected result"),
            };
            if (finalResult != null)
            {
                return finalResult;
            }
        }

        result = ExceedingSpeedLimit(train);
        return result is ResultsCalculateTimeForSegment.ExceedingSpeedLimit
            ? new ResultForRoute.ExceedingSpeedLimit()
            : new ResultForRoute.SuccessRoute(train.RouteTime);
    }

    private ResultsCalculateTimeForSegment ExceedingSpeedLimit(Train train)
    {
        return train.Speed > FinalSpeedLimit.Limit
            ? new ResultsCalculateTimeForSegment.ExceedingSpeedLimit()
            : new ResultsCalculateTimeForSegment.SuccessSimulate();
    }
}