using Itmo.ObjectOrientedProgramming.Lab1.Contracts;
using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;
using Xunit;
using Xunit.Abstractions;

namespace Lab1.Tests;

public class RunRouteTests(ITestOutputHelper testOutputHelper)
{
    [Fact]
    public void SuccessRunRoute_WithForcedRailway_And_RegularRailway()
    {
        var train = new Train(new Mass(500), new Force(1000), new TimeAccuracy(3.5));

        const double railwaySpeedLimit = 35;

        var segments = new List<IRouteSegments>
        {
            new MagnetisedRailway(new Duration(300), new Force(150)),

            new RegularRailway(new Duration(250)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        var successResult = result as ResultForRoute.SuccessRoute;

        Assert.NotNull(successResult);
        Assert.True(result is ResultForRoute.SuccessRoute);

        testOutputHelper.WriteLine(
            $"Route passed successfully at time {Math.Round(successResult.Time, 2)}");
    }

    [Fact]
    public void FailureRunRoute_WithOverForcedRailway_And_RegularRailway()
    {
        var train = new Train(new Mass(500), new Force(10000), new TimeAccuracy(3.5));

        const double railwaySpeedLimit = 120;

        var segments = new List<IRouteSegments>
        {
            new MagnetisedRailway(new Duration(500), new Force(9000)),

            new RegularRailway(new Duration(1000)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        Assert.True(result is ResultForRoute.ExceedingSpeedLimit);
        testOutputHelper.WriteLine($"Route passed, but train won't stop. Fatal failure!");
    }

    [Fact]
    public void SuccessRunRout_WithForcedRailway_Station_And_Few_RegularRailway()
    {
        var train = new Train(new Mass(500), new Force(1000), new TimeAccuracy(3.5));

        const double railwaySpeedLimit = 300;

        var segments = new List<IRouteSegments>
        {
            new MagnetisedRailway(new Duration(300), new Force(200)),

            new Station(new Duration(5), new SpeedLimit(200)),

            new RegularRailway(new Duration(250)),

            new RegularRailway(new Duration(500)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        var successResult = result as ResultForRoute.SuccessRoute;

        Assert.NotNull(successResult);
        Assert.True(result is ResultForRoute.SuccessRoute);

        testOutputHelper.WriteLine(
            $"Route passed successfully at time {Math.Round(successResult.Time, 2)}");
    }

    [Fact]
    public void FailureRunRoute_WithOverForcedRailway_Station_And_RegularRailway()
    {
        var train = new Train(new Mass(500), new Force(5000), new TimeAccuracy(1));

        const double railwaySpeedLimit = 200;

        var segments = new List<IRouteSegments>
        {
            new MagnetisedRailway(new Duration(300), new Force(4950)),

            new Station(new Duration(4), new SpeedLimit(70)),

            new RegularRailway(new Duration(250)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        var numberOfTheSegment = result as ResultForRoute.ExceedingStationSpeedLimit;

        Assert.NotNull(numberOfTheSegment);
        Assert.True(result is ResultForRoute.ExceedingStationSpeedLimit);

        testOutputHelper.WriteLine(
            $"Exceeding speed limit of the station, " +
            $"route failed on segment {numberOfTheSegment.Number}");
    }

    [Fact]
    public void FailureRunRoute_WithOverForcedRailway_Station_And_Few_RegularRailways()
    {
        var train = new Train(new Mass(500), new Force(5000), new TimeAccuracy(3.5));

        const double railwaySpeedLimit = 60;

        var segments = new List<IRouteSegments>
        {
            new MagnetisedRailway(new Duration(300), new Force(4950)),

            new RegularRailway(new Duration(250)),

            new Station(new Duration(5), new SpeedLimit(100)),

            new RegularRailway(new Duration(1000)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        Assert.True(result is ResultForRoute.ExceedingSpeedLimit);
        testOutputHelper.WriteLine($"Route passed, but train won't stop. Fatal failure!");
    }

    [Fact]
    public void SuccessRunRoute_With_Several_ForcedRailways()
    {
        var train = new Train(new Mass(500), new Force(5000), new TimeAccuracy(3.5));

        const double railwaySpeedLimit = 300;

        var segments = new List<IRouteSegments>
        {
            new MagnetisedRailway(new Duration(500), new Force(4990)),

            new RegularRailway(new Duration(250)),

            new MagnetisedRailway(new Duration(400), new Force(-2500)),

            new Station(new Duration(5), new SpeedLimit(100)),

            new RegularRailway(new Duration(300)),

            new MagnetisedRailway(new Duration(10000), new Force(2000)),

            new RegularRailway(new Duration(250)),

            new MagnetisedRailway(new Duration(1000), new Force(-2500)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        var successResult = result as ResultForRoute.SuccessRoute;

        Assert.NotNull(successResult);
        Assert.True(result is ResultForRoute.SuccessRoute);

        testOutputHelper.WriteLine(
            $"Route passed successfully at time {Math.Round(successResult.Time, 2)}");
    }

    [Fact]
    public void FailureRunRoute_With_Only_RegularRailway()
    {
        var train = new Train(new Mass(500), new Force(1000), new TimeAccuracy(3.5));

        const double railwaySpeedLimit = 300;

        var segments = new List<IRouteSegments>
        {
            new RegularRailway(new Duration(250)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        var numberOfTheSegment = result as ResultForRoute.NonPositiveVelocity;
        Assert.NotNull(numberOfTheSegment);

        Assert.True(result is ResultForRoute.NonPositiveVelocity);
        testOutputHelper.WriteLine(
            $"Train is not moving, route failed on segment {numberOfTheSegment.Number}");
    }

    [Fact]
    public void FailureRunRoute_With2Equal_Length_ForcedRailways()
    {
        var train = new Train(new Mass(500), new Force(1000), new TimeAccuracy(3.5));

        const double railwaySpeedLimit = 300;

        var segments = new List<IRouteSegments>
        {
            new MagnetisedRailway(new Duration(300), new Force(150)),

            new MagnetisedRailway(new Duration(300), new Force(-300)),
        };

        var route = new Route(segments, railwaySpeedLimit);

        ResultForRoute result = route.SuccessRunRoute(train);

        var numberOfTheSegment = result as ResultForRoute.NonPositiveVelocity;
        Assert.NotNull(numberOfTheSegment);

        Assert.True(result is ResultForRoute.NonPositiveVelocity);
        testOutputHelper.WriteLine(
            $"The velocity of the train is non-positive, " +
            $"Route failed on segment {numberOfTheSegment.Number}");
    }
}