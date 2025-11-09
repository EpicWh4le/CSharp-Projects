namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record ResultsCalculateTimeForSegment
{
    private ResultsCalculateTimeForSegment() { }

    public sealed record OverloadForce : ResultsCalculateTimeForSegment;

    public sealed record SuccessSimulate : ResultsCalculateTimeForSegment;

    public sealed record NonPositiveVelocity : ResultsCalculateTimeForSegment;

    public sealed record ExceedingStationSpeedLimit : ResultsCalculateTimeForSegment;

    public sealed record ExceedingSpeedLimit : ResultsCalculateTimeForSegment;
}