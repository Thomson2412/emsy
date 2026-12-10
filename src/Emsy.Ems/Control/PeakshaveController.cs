namespace Emsy.Ems.Control;

/// <summary>
/// Pure peakshave calculation, no I/O.
/// Assumption: the battery is behind the grid meter, so the grid load includes
/// the battery power. The controller first removes the battery from the reading:
///   site load = grid load - current setpoint
/// </summary>
public sealed class PeakshaveController(EmsOptions options)
{
    public double CalculateSetpointKw(double gridLoadKw, double currentSetpointKw, double stateOfChargePercent)
    {
        var siteLoadKw = gridLoadKw - currentSetpointKw;

        var setpointKw = siteLoadKw switch
        {
            // Peakshaving: discharge the import above the limit.
            _ when siteLoadKw > options.ImportLimitKw => -(siteLoadKw - options.ImportLimitKw),
            // Surplus charging: charge with the export.
            < 0 => -siteLoadKw,
            // Between no export and the import limit: idle.
            _ => 0,
        };

        setpointKw = Math.Clamp(setpointKw, -options.MaxPcsPowerKw, options.MaxPcsPowerKw);

        if (stateOfChargePercent <= 0 && setpointKw < 0)
        {
            return 0; // Empty battery: no discharging.
        }

        if (stateOfChargePercent >= 100 && setpointKw > 0)
        {
            return 0; // Full battery: no charging.
        }

        return setpointKw;
    }
}
