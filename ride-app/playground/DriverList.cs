using RideApp.Common;

namespace RideApp.Playground;

/// <summary>The old way: one list of every driver. Every search reads all of it.</summary>
public class DriverList
{
    private readonly List<Point> _drivers = []; // the index is the driver id

    public void Add(Point position) => _drivers.Add(position);

    public void Update(int driverId, Point position) => _drivers[driverId] = position;

    public (List<int> Drivers, int Checks) FindNearby(Point rider, double radiusKm)
    {
        var found = new List<int>();
        int checks = 0;

        for (int id = 0; id < _drivers.Count; id++)
        {
            checks++;
            if (_drivers[id].DistanceTo(rider) <= radiusKm) found.Add(id);
        }

        return (found, checks);
    }
}
