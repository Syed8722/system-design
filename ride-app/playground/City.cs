using RideApp.Common;

namespace RideApp.Playground;

/// <summary>
/// A make-believe city with about one driver in each square.
/// More drivers means a bigger city, not a more crowded one.
/// </summary>
public record City(int Drivers, int Columns, int Rows)
{
    public static City For(int drivers)
    {
        double scale = Math.Sqrt(drivers / 40.0);
        return new City(drivers, (int)Math.Round(8 * scale), (int)Math.Round(5 * scale));
    }

    /// <summary>In the middle of the city, just left of a line between two squares.</summary>
    public Point Rider => new(Columns / 2 - 0.1, Rows / 2 + 0.5);

    /// <summary>Same start every time. Driver 7 is the closest to the rider, but just across the line.</summary>
    public List<Point> StartPositions()
    {
        var acrossTheLine = new Point(Round(Rider.X + 0.3), Round(Rider.Y - 0.1));
        var sameSquare = new Point(Round(Rider.X - 0.55), Round(Rider.Y - 0.1));
        var random = new Random(4);
        var positions = new List<Point>();

        while (positions.Count < Drivers)
        {
            if (positions.Count == 7) { positions.Add(acrossTheLine); continue; }
            if (positions.Count == 12) { positions.Add(sameSquare); continue; }

            var p = new Point(Round(0.15 + random.NextDouble() * (Columns - 0.3)), Round(0.2 + random.NextDouble() * (Rows - 0.5)));
            bool crowded = p.DistanceTo(Rider) < 0.65 || p.DistanceTo(acrossTheLine) < 0.4
                || p.DistanceTo(sameSquare) < 0.4 || positions.Any(q => q.DistanceTo(p) < 0.4);
            if (!crowded) positions.Add(p);
        }

        return positions;
    }

    private static double Round(double km) => Math.Round(km, 2);
}
