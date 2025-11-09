namespace Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

public record Force
{
    public double Value { get; }

    public Force(double force)
    {
        if (force == 0)
            throw new ArgumentException("Force cannot be zero for Boosted Railway", nameof(force));
        Value = force;
    }

    public bool IsPositive()
    {
        return Value >= 0;
    }
}