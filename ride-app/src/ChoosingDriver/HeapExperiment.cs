namespace RideApp.ChoosingDriver;

/// <summary>The best driver says no. How many drivers do we look at to find the next best?</summary>
public static class HeapExperiment
{
    public static void Run()
    {
        Console.WriteLine("Drivers waiting   Plain list   Heap (average)");
        foreach (int count in new[] { 9, 100, 1_000, 10_000 })
        {
            var (list, heap) = RunOnce(count, refusals: Math.Min(count - 1, 100), new Random(1));
            Console.WriteLine($"{count,15:N0}   {list,10:N0}   {heap,14:F1}");
        }
    }

    /// <summary>Several drivers say no, one after another. Returns the average number of checks for each.</summary>
    private static (double List, double Heap) RunOnce(int count, int refusals, Random random)
    {
        var ranking = new FastestPickupFirst();
        var heap = new DriverHeap(ranking);
        var list = new List<DriverOption>();

        // Shuffled, so no two drivers have the same time and both ways must give the same answer.
        int[] minutes = Enumerable.Range(1, count).ToArray();
        random.Shuffle(minutes);
        foreach (int m in minutes)
        {
            var driver = new DriverOption($"Driver {m}", 0, m);
            heap.Add(driver);
            list.Add(driver);
        }

        long listChecks = 0;
        int heapStart = heap.Checks;

        for (int i = 0; i < refusals; i++)
        {
            list.Remove(heap.RemoveBest());

            // The plain way: look at everyone who is left.
            var next = list[0];
            foreach (var driver in list)
            {
                listChecks++;
                if (ranking.Score(driver) < ranking.Score(next)) next = driver;
            }

            if (next != heap.Best) throw new Exception("The two ways disagree.");
        }

        return ((double)listChecks / refusals, (double)(heap.Checks - heapStart) / refusals);
    }
}
