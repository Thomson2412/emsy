namespace Emsy.Simulator.Site;

/// <summary>
/// The physics of the site, hidden from the EMS.
/// Grid load = site load + battery power (assumption: battery is behind the grid meter).
/// </summary>
public sealed class SiteModel(SimulatorOptions options)
{
    public double SiteLoadKw { get; set; }

    /// <summary>Battery power in kW, equal to the PCS setpoint. Positive charges.</summary>
    public double SetpointKw => throw new NotImplementedException();

    public double GridLoadKw => throw new NotImplementedException();

    public double StateOfChargePercent => throw new NotImplementedException();

    public void SetSetpointKw(double setpointKw) =>
        throw new NotImplementedException();

    /// <summary>Moves time forward: updates the State of Charge from the battery power.</summary>
    public void Advance(TimeSpan elapsed) =>
        throw new NotImplementedException();
}
