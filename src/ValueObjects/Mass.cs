namespace Itmo.ObjectOrientedProgramming.Lab1.ValueObjects;

public record Mass
{
    public double Weight { get; private set; }

    public Mass(double weight)
    {
        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than 0", nameof(weight));
        Weight = weight;
    }
}