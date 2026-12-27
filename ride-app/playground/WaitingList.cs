using RideApp.ChoosingDriver;

namespace RideApp.Playground;

/// <summary>A plain list, to race against the heap. When the best driver says no, look at everyone again.</summary>
public class WaitingList(IDriverRanking ranking)
{
    private readonly List<DriverOption> _drivers = [];

    public DriverOption? Best { get; private set; }
    public int Checks { get; private set; }

    public void Add(DriverOption driver)
    {
        _drivers.Add(driver);
        if (Best is not null) Checks++;
        if (Best is null || ranking.Score(driver) < ranking.Score(Best)) Best = driver;
    }

    public void RemoveBest()
    {
        if (Best is null) return;
        _drivers.Remove(Best);
        Best = null;

        foreach (var driver in _drivers)
        {
            Checks++;
            if (Best is null || ranking.Score(driver) < ranking.Score(Best)) Best = driver;
        }
    }
}
