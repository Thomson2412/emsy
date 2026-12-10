namespace Emsy.Ems.Control;

/// <summary>
/// Pure peakshave calculation, no I/O.
/// site load = grid load - current setpoint (battery is behind the grid meter, see RAW.md).
/// </summary>
public sealed class PeakshaveController(EmsOptions options)
{
    public double CalculateSetpointKw(double gridLoadKw, double currentSetpointKw, double stateOfChargePercent) =>
        throw new NotImplementedException();
}
