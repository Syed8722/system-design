using System.Globalization;
using RideApp.Common;
using RideApp.NearbyDrivers;

// dotnet run                 book a ride from the middle of the city
// dotnet run -- 12.5 8       book a ride from x = 12.5 km, y = 8 km
// dotnet run -- experiment   run the test behind the numbers in episode 1

if (args is ["experiment"])
{
    Experiment.Run();
    return;
}

const double CityKm = 30;
const double RadiusKm = 1;

var rider = new Point(CityKm / 2, CityKm / 2);
if (args.Length > 0)
{
    if (args.Length != 2 || !TryReadKm(args[0], out double x) || !TryReadKm(args[1], out double y))
    {
        Console.WriteLine($"Give two numbers from 0 to {CityKm}, for example: dotnet run -- 12.5 8");
        return;
    }
    rider = new Point(x, y);
}

var city = new City(CityKm, driverCount: 5_000, new Random(1));
var grid = new DriverGrid(squareSizeKm: 1);
for (int id = 0; id < city.Drivers.Length; id++) grid.Update(id, city.Drivers[id]);

// Episode 1: who is near the rider?
var (nearby, checks) = grid.FindNearby(rider, RadiusKm);

Console.WriteLine($"Rider at ({rider.X:0.##}, {rider.Y:0.##}). Checked {checks} drivers out of {city.Drivers.Length:N0}.");
Console.WriteLine($"{nearby.Count} within {RadiusKm} km. The closest five:");
foreach (int id in nearby.OrderBy(id => city.Drivers[id].DistanceTo(rider)).Take(5))
    Console.WriteLine($"  Driver {id,4}   {city.Drivers[id].DistanceTo(rider) * 1000:F0} m away");

static bool TryReadKm(string text, out double km) =>
    double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out km) && km is >= 0 and <= CityKm;
