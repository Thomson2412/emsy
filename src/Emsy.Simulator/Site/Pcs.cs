namespace Emsy.Simulator.Site;

/// <summary>
/// Simulated Power Conversion System.
/// Positive setpoint charges, negative discharges.
/// Assumption: the setpoint is reached immediately (no ramp rate).
/// </summary>
public sealed class Pcs
{
    public double SetpointKw { get; private set; }

    public BatteryState BatteryState => SetpointKw switch
    {
        > 0 => BatteryState.Charging,
        < 0 => BatteryState.Discharging,
        _ => BatteryState.Idle,
    };

    public void SetSetpointKw(double setpointKw)
    {
        if (!double.IsFinite(setpointKw))
        {
            throw new ArgumentOutOfRangeException(nameof(setpointKw), setpointKw, "Setpoint must be a finite number.");
        }

        SetpointKw = setpointKw;
    }
}
