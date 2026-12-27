using RideApp.Common;

namespace RideApp.NearbyDrivers;

/// <summary>
/// Splits the city into squares and remembers which drivers are in each one.
/// Key: the square. Value: the drivers inside it.
/// The square must be at least as wide as the search radius, otherwise
/// the eight neighbours are not enough.
/// </summary>
public sealed class DriverGrid(double squareSizeKm)
{
    private readonly Dictionary<(int Column, int Row), HashSet<int>> _squares = new();
    private readonly Dictionary<int, Point> _positions = new();

    /// <summary>Adds a driver, or moves them. They change lists only when they cross into a new square.</summary>
    public void Update(int driverId, Point position)
    {
        var newSquare = SquareOf(position);

        if (_positions.TryGetValue(driverId, out var old))
        {
            var oldSquare = SquareOf(old);
            if (oldSquare != newSquare)
            {
                _squares[oldSquare].Remove(driverId);
                DriversIn(newSquare).Add(driverId);
            }
        }
        else
        {
            DriversIn(newSquare).Add(driverId);
        }

        _positions[driverId] = position;
    }

    /// <summary>
    /// Finds drivers within the radius.
    /// rings = 0 checks only the rider's square. rings = 1 also checks the eight around it.
    /// </summary>
    public (List<int> Drivers, int Checks) FindNearby(Point rider, double radiusKm, int rings = 1)
    {
        var found = new List<int>();
        int checks = 0;
        var (column, row) = SquareOf(rider);

        for (int c = column - rings; c <= column + rings; c++)
        for (int r = row - rings; r <= row + rings; r++)
        {
            if (!_squares.TryGetValue((c, r), out var drivers)) continue;

            foreach (int id in drivers)
            {
                checks++;
                if (_positions[id].DistanceTo(rider) <= radiusKm) found.Add(id);
            }
        }

        return (found, checks);
    }

    private (int, int) SquareOf(Point p) =>
        ((int)Math.Floor(p.X / squareSizeKm), (int)Math.Floor(p.Y / squareSizeKm));

    private HashSet<int> DriversIn((int, int) square)
    {
        if (!_squares.TryGetValue(square, out var drivers))
            _squares[square] = drivers = new HashSet<int>();
        return drivers;
    }
}
