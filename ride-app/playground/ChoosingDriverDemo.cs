using System.Reflection;
using RideApp.ChoosingDriver;

namespace RideApp.Playground;

/// <summary>Episode 2. The page sends the drivers, and this runs the real heap.</summary>
public static class ChoosingDriverDemo
{
    public record Start(string RankBy, List<DriverOption> Drivers);

    public static void MapChoosingDriver(this WebApplication app)
    {
        var gate = new object(); // one request at a time: these classes are not thread-safe
        var oldWay = new WaitingList(new FastestPickupFirst());
        var newWay = new DriverHeap(new FastestPickupFirst());

        app.MapPost("/choosing/start", (Start start) =>
        {
            lock (gate)
            {
                // Strategy: only the rule changes. The heap stays the same.
                IDriverRanking ranking = start.RankBy == "distance" ? new ClosestFirst() : new FastestPickupFirst();
                oldWay = new WaitingList(ranking);
                newWay = new DriverHeap(ranking);
                foreach (var driver in start.Drivers)
                {
                    oldWay.Add(driver);
                    newWay.Add(driver);
                }
                return State(0);
            }
        });

        // The top driver says no. Breakpoint: DriverHeap.RemoveBest.
        app.MapPost("/choosing/no", () =>
        {
            lock (gate)
            {
                if (newWay.Count == 0) return Results.BadRequest();
                int before = newWay.Swaps.Count;
                oldWay.RemoveBest();
                newWay.RemoveBest();
                return Results.Ok(State(before));
            }
        });

        // A driver comes online. Breakpoint: DriverHeap.Add.
        app.MapPost("/choosing/online", (DriverOption driver) =>
        {
            lock (gate)
            {
                int before = newWay.Swaps.Count;
                oldWay.Add(driver);
                newWay.Add(driver);
                return State(before);
            }
        });

        object State(int swapsBefore) => new
        {
            list = Peek(oldWay, "_drivers"),
            heap = Peek(newWay, "_heap"),
            swaps = newWay.Swaps.Skip(swapsBefore).Select(s => new { from = s.From, to = s.To }),
            listChecks = oldWay.Checks,
            heapChecks = newWay.Checks
        };
    }

    // Private fields, shown only so you can see inside.
    private static List<string> Peek(object owner, string field) =>
        ((List<DriverOption>)owner.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(owner)!)
        .Select(d => d.Name).ToList();
}
