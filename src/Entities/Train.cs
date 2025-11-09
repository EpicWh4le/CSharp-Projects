using Itmo.ObjectOrientedProgramming.Lab1.Results;
using Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Train
{
    public Train(Mass mass, Force maxForce, TimeAccuracy timeAccuracy)
    {
        if (!maxForce.IsPositive())
        {
            throw new ArgumentException("Force cannot be zero for Boosted Railway", nameof(maxForce));
        }

        _maxForce = maxForce;
        TimePrecision = timeAccuracy;
        _mass = mass;
    }

    public double RouteTime { get; private set; }

    public double Speed { get; private set; }

    private TimeAccuracy TimePrecision { get; }

    private readonly Mass _mass;

    private readonly Force _maxForce;

    private double _acceleration;

    public ResultsCalculateTimeForSegment CalculateTime(double duration, double aplliedForce)
    {
        if (aplliedForce == 0)
        {
            if (Speed <= 0)
            {
                return new ResultsCalculateTimeForSegment.NonPositiveVelocity();
            }

            RouteTime += duration / Speed / TimePrecision.Time;
            _acceleration = 0;
        }
        else
        {
            double path = 0;

            if (Math.Abs(aplliedForce) > _maxForce.Value)
            {
                return new ResultsCalculateTimeForSegment.OverloadForce();
            }

            _acceleration = aplliedForce / _mass.Weight;
            while (path < duration)
            {
                if (Speed <= 0 && RouteTime != 0)
                {
                    return new ResultsCalculateTimeForSegment.NonPositiveVelocity();
                }

                ++RouteTime;
                ResultSpeed();
                path += PassedPath();
            }
        }

        return new ResultsCalculateTimeForSegment.SuccessSimulate();
    }

    public ResultsCalculateTimeForSegment TimeAtStation(double duration, double limit)
    {
        if (limit < Speed)
        {
            return new ResultsCalculateTimeForSegment.ExceedingStationSpeedLimit();
        }

        _acceleration = 0;
        RouteTime += duration;
        Speed = limit;
        return new ResultsCalculateTimeForSegment.SuccessSimulate();
    }

    private void ResultSpeed()
    {
        Speed += _acceleration * TimePrecision.Time;
    }

    private double PassedPath()
    {
        return Speed * TimePrecision.Time;
    }
}