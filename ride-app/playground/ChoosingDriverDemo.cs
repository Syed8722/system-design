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
        var heap = new DriverHeap(new FastestPickupFirst());

        app.MapPost("/choosing/start", (Start start) =>
        {
            lock (gate)
            {
                // Strategy: only the rule changes. The heap stays the same.
                IDriverRanking ranking = start.RankBy == "distance" ? new ClosestFirst() : new FastestPickupFirst();
                heap = new DriverHeap(ranking);
                foreach (var driver in start.Drivers) heap.Add(driver);
                return State(0);
            }
        });

        // The top driver says no. Breakpoint: DriverHeap.RemoveBest.
        app.MapPost("/choosing/no", () =>
        {
            lock (gate)
            {
                if (heap.Count == 0) return Results.BadRequest();
                int before = heap.Swaps.Count;
                heap.RemoveBest();
                return Results.Ok(State(before));
            }
        });

        // A driver comes online. Breakpoint: DriverHeap.Add.
        app.MapPost("/choosing/online", (DriverOption driver) =>
        {
            lock (gate)
            {
                int before = heap.Swaps.Count;
                heap.Add(driver);
                return State(before);
            }
        });

        app.MapPost("/choosing/race", (int drivers) => Race(Math.Clamp(drivers, 9, 10_000)));

        object State(int swapsBefore) => new
        {
            heap = Peek(heap),
            swaps = heap.Swaps.Skip(swapsBefore).Select(s => new { from = s.From, to = s.To }),
            checks = heap.Checks
        };
    }

    /// <summary>A plain list or a heap: the best driver says no, so how many checks does each need to find the next one?</summary>
    private static object Race(int drivers)
    {
        var list = new WaitingList(new FastestPickupFirst());
        var heap = new DriverHeap(new FastestPickupFirst());

        // Shuffled, with no two times the same, so both must give the same answer.
        int[] minutes = Enumerable.Range(1, drivers).ToArray();
        Random.Shared.Shuffle(minutes);
        foreach (int m in minutes)
        {
            var driver = new DriverOption($"Driver {m}", 0, m);
            list.Add(driver);
            heap.Add(driver);
        }

        int listBefore = list.Checks, heapBefore = heap.Checks;
        list.RemoveBest();
        heap.RemoveBest();
        return new { list = list.Checks - listBefore, heap = heap.Checks - heapBefore, same = list.Best == heap.Best };
    }

    // A private field, shown only so you can see inside.
    private static List<string> Peek(DriverHeap heap) =>
        ((List<DriverOption>)typeof(DriverHeap).GetField("_heap", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(heap)!)
        .Select(d => d.Name).ToList();
}
