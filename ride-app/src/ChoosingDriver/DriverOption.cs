namespace RideApp.ChoosingDriver;

/// <summary>
/// A nearby driver who could take the ride.
/// The pickup time is given to us for now. Working it out is a later episode.
/// </summary>
public sealed record DriverOption(string Name, double DistanceKm, int PickupMinutes);
