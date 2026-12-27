namespace RideApp.Common;

/// <summary>A simulated city with drivers spread evenly across it.</summary>
public sealed class City(double sizeKm, int driverCount, Random random)
{
    public double SizeKm => sizeKm;

    /// <summary>Driver positions. The index is the driver's id.</summary>
    public Point[] Drivers { get; } =
        Enumerable.Range(0, driverCount).Select(_ => new Point(random.NextDouble() * sizeKm, random.NextDouble() * sizeKm)).ToArray();
}
