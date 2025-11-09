namespace Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

public record TimeAccuracy
{
    public double Time { get; }

    public TimeAccuracy(double accuracy)
    {
        if (accuracy <= 0)
            throw new ArgumentException("Time accuracy cannot be non-positive", nameof(accuracy));
        Time = accuracy;
    }
}