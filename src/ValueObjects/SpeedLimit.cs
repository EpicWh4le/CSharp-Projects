namespace Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

public record SpeedLimit
{
    public double Limit { get; }

    public SpeedLimit(double limit)
    {
        if (limit < 0)
            throw new ArgumentException("Speed limit must be non-negative", nameof(limit));
        Limit = limit;
    }
}