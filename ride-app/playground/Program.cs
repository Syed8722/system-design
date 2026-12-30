using System.Reflection;
using RideApp.Common;
using RideApp.NearbyDrivers;
using RideApp.Playground;

const double SquareKm = 1, RadiusKm = 1;
const int FewestDrivers = 40, MostDrivers = 5000;

var gate = new object(); // one request at a time: these classes are not thread-safe
DriverList oldWay = null!;
DriverGrid newWay = null!;
City city = null!;
Reset(FewestDrivers);

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/state", () => { lock (gate) return State(); });
app.MapPost("/reset", (int drivers) => { lock (gate) { Reset(Math.Clamp(drivers, FewestDrivers, MostDrivers)); return State(); } });

// You drop a car. Breakpoints: DriverList.Update (old way) and DriverGrid.Update (new way).
app.MapPost("/drivers/{id:int}", (int id, Point to) =>
{
    if (id < 0 || id >= city.Drivers) return Results.NotFound();
    lock (gate)
    {
        oldWay.Update(id, to);
        newWay.Update(id, to);
        return Results.Ok(State());
    }
});

// You search. Breakpoints: FindNearby in DriverList (old way) and DriverGrid (new way).
app.MapGet("/search", (double x, double y, int rings) =>
{
    lock (gate)
    {
        var rider = new Point(x, y);
        var a = oldWay.FindNearby(rider, RadiusKm);
        var b = newWay.FindNearby(rider, RadiusKm, rings);
        return new
        {
            oldWay = new { found = a.Drivers, checks = a.Checks },
            newWay = new { found = b.Drivers, checks = b.Checks }
        };
    }
});

app.MapChoosingDriver(); // episode 2

Console.WriteLine("Open http://localhost:5080");
app.Run();

void Reset(int drivers)
{
    city = City.For(drivers);
    oldWay = new DriverList();
    newWay = new DriverGrid(SquareKm);
    var positions = city.StartPositions();
    for (int id = 0; id < positions.Count; id++)
    {
        oldWay.Add(positions[id]);
        newWay.Update(id, positions[id]);
    }
}

object State() => new
{
    city = new { city.Columns, city.Rows, city.Rider },
    list = Peek<List<Point>>(oldWay, "_drivers"),
    squares = Peek<Dictionary<(int Column, int Row), HashSet<int>>>(newWay, "_squares")
        .Where(s => s.Value.Count > 0)
        .Select(s => new { column = s.Key.Column, row = s.Key.Row, drivers = s.Value }),
    positions = Peek<Dictionary<int, Point>>(newWay, "_positions")
        .Select(p => new { id = p.Key, p.Value.X, p.Value.Y })
};

// These fields are private, and should stay private. The playground peeks inside only to show them to you.
static T Peek<T>(object owner, string field) =>
    (T)owner.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(owner)!;
