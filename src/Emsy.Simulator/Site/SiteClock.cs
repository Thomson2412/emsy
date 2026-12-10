using System.Diagnostics;

namespace Emsy.Simulator.Site;

/// <summary>Moves the site forward in time: applies the load profile and charges/discharges the battery.</summary>
public sealed class SiteClock(SiteModel site, LoadProfile profile, SimulatorOptions options) : BackgroundService
{
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(100);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var previous = TimeSpan.Zero;
        site.SiteLoadKw = profile.SiteLoadKwAt(TimeSpan.Zero);

        using var timer = new PeriodicTimer(Tick);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var now = stopwatch.Elapsed;
            site.Advance((now - previous) * options.TimeScale);
            site.SiteLoadKw = profile.SiteLoadKwAt(now);
            previous = now;
        }
    }
}
