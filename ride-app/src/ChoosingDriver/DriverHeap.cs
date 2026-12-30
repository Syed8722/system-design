namespace RideApp.ChoosingDriver;

/// <summary>
/// Keeps the best driver ready at the top.
/// It is a tree stored in a list, with one rule: every parent is at least as good as its children.
/// The children of index i are at 2i + 1 and 2i + 2. The parent of i is at (i - 1) / 2.
/// .NET has PriorityQueue for this. We write our own here to see how it works.
/// </summary>
public sealed class DriverHeap(IDriverRanking ranking)
{
    private readonly List<DriverOption> _heap = [];

    public int Count => _heap.Count;

    /// <summary>How many drivers we have looked at so far. Only for comparing with a plain list.</summary>
    public int Checks { get; private set; }

    /// <summary>Every swap, as two positions in the list. Only for showing the steps.</summary>
    public List<(int From, int To)> Swaps { get; } = [];

    /// <summary>The best driver, without removing them. No searching needed.</summary>
    public DriverOption? Best => _heap.Count > 0 ? _heap[0] : null;

    /// <summary>A driver comes online. Add them at the bottom and let them climb.</summary>
    public void Add(DriverOption driver)
    {
        _heap.Add(driver);
        int child = _heap.Count - 1;

        while (child > 0)
        {
            int parent = (child - 1) / 2;
            if (!IsBetter(child, parent)) break;
            Swap(child, parent);
            child = parent;
        }
    }

    /// <summary>The best driver says no. Move the last driver to the top and let them sink.</summary>
    public DriverOption RemoveBest()
    {
        if (_heap.Count == 0) throw new InvalidOperationException("There are no drivers.");

        var best = _heap[0];
        int last = _heap.Count - 1;
        _heap[0] = _heap[last];
        _heap.RemoveAt(last);

        int parent = 0;
        while (true)
        {
            int left = 2 * parent + 1, right = left + 1, winner = parent;
            if (left < _heap.Count && IsBetter(left, winner)) winner = left;
            if (right < _heap.Count && IsBetter(right, winner)) winner = right;
            if (winner == parent) break;
            Swap(parent, winner);
            parent = winner;
        }

        return best;
    }

    private bool IsBetter(int a, int b)
    {
        Checks++;
        return ranking.Score(_heap[a]) < ranking.Score(_heap[b]);
    }

    private void Swap(int a, int b)
    {
        (_heap[a], _heap[b]) = (_heap[b], _heap[a]);
        Swaps.Add((a, b));
    }
}
