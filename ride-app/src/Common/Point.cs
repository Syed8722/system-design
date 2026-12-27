namespace RideApp.Common;

/// <summary>A position on a flat map, in kilometres.</summary>
public readonly record struct Point(double X, double Y)
{
    public double DistanceTo(Point other)
    {
        double dx = X - other.X, dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
