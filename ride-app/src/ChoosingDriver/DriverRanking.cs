namespace RideApp.ChoosingDriver;

/// <summary>
/// Decides who is better. A lower score is better.
/// This is the Strategy pattern: we can change the rule without touching the heap.
/// </summary>
public interface IDriverRanking
{
    double Score(DriverOption driver);
}

/// <summary>The obvious rule, and the wrong one when a river is in the way.</summary>
public sealed class ClosestFirst : IDriverRanking
{
    public double Score(DriverOption driver) => driver.DistanceKm;
}

/// <summary>The better rule: who reaches the rider first?</summary>
public sealed class FastestPickupFirst : IDriverRanking
{
    public double Score(DriverOption driver) => driver.PickupMinutes;
}
