namespace Emsy.Simulator.Site;

/// <summary>
/// Simulated grid meter at the grid connection. Import is positive, export is negative.
/// Assumption: the battery is behind the grid meter, so the meter measures
/// the site load plus the battery power (PCS setpoint).
/// </summary>
public sealed class GridMeter(Pcs pcs)
{
    /// <summary>Load of the site without the battery, e.g. machines minus solar production.</summary>
    public double SiteLoadKw { get; set; }

    public double LoadKw => SiteLoadKw + pcs.SetpointKw;
}
