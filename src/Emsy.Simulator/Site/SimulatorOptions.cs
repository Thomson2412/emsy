namespace Emsy.Simulator.Site;

public sealed record SimulatorOptions
{
    public double BatteryCapacityKwh { get; init; } = 100;
    public double StartStateOfChargePercent { get; init; } = 50;

    /// <summary>
    /// Simulated battery seconds per real second, so the State of Charge changes
    /// visibly during a short demo. 1 means real time.
    /// </summary>
    public double TimeScale { get; init; } = 60;
}
