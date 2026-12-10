namespace Emsy.Simulator.Site;

/// <summary>
/// Site load over time, without the battery. Repeats every minute so a short run
/// shows every situation: normal use, a peak above the import limit, a smaller peak,
/// and solar export.
/// </summary>
public sealed class LoadProfile
{
    private static readonly (TimeSpan Until, double SiteLoadKw)[] Segments =
    [
        (TimeSpan.FromSeconds(10), 60),   // normal use, below the limit
        (TimeSpan.FromSeconds(25), 130),  // machine starts: peak above the limit
        (TimeSpan.FromSeconds(35), 115),  // peak gets smaller
        (TimeSpan.FromSeconds(45), 40),   // quiet
        (TimeSpan.FromSeconds(60), -40),  // solar surplus: export
    ];

    private static readonly TimeSpan Period = Segments[^1].Until;

    public double SiteLoadKwAt(TimeSpan elapsed)
    {
        var positionInPeriod = TimeSpan.FromTicks(elapsed.Ticks % Period.Ticks);
        return Segments.First(segment => positionInPeriod < segment.Until).SiteLoadKw;
    }
}
