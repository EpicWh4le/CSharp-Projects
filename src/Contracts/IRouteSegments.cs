using Itmo.ObjectOrientedProgramming.Lab1.Entities;
using Itmo.ObjectOrientedProgramming.Lab1.Results;

namespace Itmo.ObjectOrientedProgramming.Lab1.Contracts;

public interface IRouteSegments
{
    ResultsCalculateTimeForSegment Simulate(Train train);
}