using Itmo.ObjectOrientedProgramming.Lab4.Models.Points;

namespace Itmo.ObjectOrientedProgramming.Lab4.Models.Routes;

public sealed record Route
{
    public Point FirstPoint { get; }

    public Point SecondPoint { get; }

    public int Distance { get; }

    public Route(Point firstPoint, Point secondPoint, int distance)
    {
        ArgumentNullException.ThrowIfNull(firstPoint);
        ArgumentNullException.ThrowIfNull(secondPoint);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(distance);

        if (firstPoint == secondPoint)
        {
            throw new ArgumentException("Route must connect different points.", nameof(secondPoint));
        }

        FirstPoint = firstPoint;
        SecondPoint = secondPoint;
        Distance = distance;
    }
}
