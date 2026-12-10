namespace Emsy.Simulator.Site;

/// <summary>
/// Simulated Battery Management System.
/// Tracks the energy in the battery and reports it as State of Charge (0-100%).
/// Assumption: no conversion losses.
/// </summary>
public sealed class Bms
{
    private readonly double _capacityKwh;
    private double _energyKwh;

    public Bms(double capacityKwh, double startStateOfChargePercent)
    {
        if (!(capacityKwh > 0))
        {
            throw new ArgumentOutOfRangeException(nameof(capacityKwh), capacityKwh, "Capacity must be above 0 kWh.");
        }

        if (startStateOfChargePercent is < 0 or > 100 or double.NaN)
        {
            throw new ArgumentOutOfRangeException(nameof(startStateOfChargePercent), startStateOfChargePercent, "State of Charge must be between 0 and 100%.");
        }

        _capacityKwh = capacityKwh;
        _energyKwh = capacityKwh * startStateOfChargePercent / 100;
    }

    public double StateOfChargePercent => _energyKwh / _capacityKwh * 100;

    /// <summary>Charges (positive power) or discharges (negative power) for the elapsed time.</summary>
    public void Apply(double powerKw, TimeSpan elapsed)
    {
        var energyKwh = _energyKwh + powerKw * elapsed.TotalHours;
        _energyKwh = Math.Clamp(energyKwh, 0, _capacityKwh);
    }
}
