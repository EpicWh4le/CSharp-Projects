namespace Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

public record Duration
{
    public double Amount { get; }

    public Duration(double value)
    {
        if (value <= 0)
            throw new ArgumentException("Duration cannot be less or equal than 0", nameof(value));
        Amount = value;
    }
}