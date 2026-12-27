using RideApp.Common;

namespace RideApp.NearbyDrivers;

/// <summary>How many drivers do we check, and how often do we miss the closest one?</summary>
public static class Experiment
{
    private const int DriverCount = 5_000;
    private const int RiderCount = 2_000;
    private const double CityKm = 30;
    private const double RadiusKm = 1;
    private const double SquareKm = 1;

    public static void Run()
    {
        for (int seed = 1; seed <= 3; seed++) RunOnce(seed);
    }

    private static void RunOnce(int seed)
    {
        var random = new Random(seed);
        var city = new City(CityKm, DriverCount, random);
        var grid = new DriverGrid(SquareKm);
        for (int id = 0; id < DriverCount; id++) grid.Update(id, city.Drivers[id]);

        long checks = 0;
        int ridersWithDrivers = 0, missedByOneSquare = 0, missedByNineSquares = 0;

        for (int i = 0; i < RiderCount; i++)
        {
            // Keep riders 1 km away from the edge of the city.
            var rider = new Point(1 + random.NextDouble() * (CityKm - 2), 1 + random.NextDouble() * (CityKm - 2));

            // The slow way: measure the distance to every driver. We trust this answer.
            int closest = Enumerable.Range(0, DriverCount).MinBy(id => city.Drivers[id].DistanceTo(rider));

            var nine = grid.FindNearby(rider, RadiusKm, rings: 1);
            checks += nine.Checks;

            if (city.Drivers[closest].DistanceTo(rider) > RadiusKm) continue; // nobody nearby

            ridersWithDrivers++;
            if (!grid.FindNearby(rider, RadiusKm, rings: 0).Drivers.Contains(closest)) missedByOneSquare++;
            if (!nine.Drivers.Contains(closest)) missedByNineSquares++;
        }

        Console.WriteLine($"Run {seed}");
        Console.WriteLine($"  Checking every driver:  {DriverCount:N0} checks per booking");
        Console.WriteLine($"  Checking nine squares:  {(double)checks / RiderCount:F0} checks per booking");
        Console.WriteLine($"  Closest driver missed, own square only:  {100.0 * missedByOneSquare / ridersWithDrivers:F1}%");
        Console.WriteLine($"  Closest driver missed, nine squares:     {100.0 * missedByNineSquares / ridersWithDrivers:F1}%");
    }
}
