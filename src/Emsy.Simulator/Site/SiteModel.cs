namespace Emsy.Simulator.Site;

/// <summary>
/// The physics of the site, hidden from the EMS.
/// Grid load = site load + battery power (assumption: battery is behind the grid meter).
/// Thread-safe: the HTTP endpoints and the simulation clock use it concurrently.
/// </summary>
public sealed class SiteModel
{
    private readonly Lock _lock = new();
    private readonly Pcs _pcs;
    private readonly Bms _bms;
    private readonly GridMeter _gridMeter;

    public SiteModel(SimulatorOptions options)
    {
        _pcs = new Pcs();
        _bms = new Bms(options.BatteryCapacityKwh, options.StartStateOfChargePercent);
        _gridMeter = new GridMeter(_pcs);
    }

    /// <summary>Load of the site without the battery.</summary>
    public double SiteLoadKw
    {
        get { lock (_lock) return _gridMeter.SiteLoadKw; }
        set { lock (_lock) _gridMeter.SiteLoadKw = value; }
    }

    /// <summary>Battery power in kW, equal to the PCS setpoint. Positive charges.</summary>
    public double SetpointKw
    {
        get { lock (_lock) return _pcs.SetpointKw; }
    }

    public BatteryState BatteryState
    {
        get { lock (_lock) return _pcs.BatteryState; }
    }

    public double GridLoadKw
    {
        get { lock (_lock) return _gridMeter.LoadKw; }
    }

    public double StateOfChargePercent
    {
        get { lock (_lock) return _bms.StateOfChargePercent; }
    }

    public void SetSetpointKw(double setpointKw)
    {
        lock (_lock) _pcs.SetSetpointKw(setpointKw);
    }

    /// <summary>Moves time forward: updates the State of Charge from the battery power.</summary>
    public void Advance(TimeSpan elapsed)
    {
        lock (_lock) _bms.Apply(_pcs.SetpointKw, elapsed);
    }
}
