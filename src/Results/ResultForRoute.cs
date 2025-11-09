namespace Itmo.ObjectOrientedProgramming.Lab1.Results;

public abstract record ResultForRoute
{
    private ResultForRoute() { }

    public sealed record OverloadForce : ResultForRoute;

    public sealed record SuccessRoute(double Time) : ResultForRoute;

    public sealed record NonPositiveVelocity(double Number) : ResultForRoute;

    public sealed record ExceedingStationSpeedLimit(double Number) : ResultForRoute;

    public sealed record ExceedingSpeedLimit : ResultForRoute;
}