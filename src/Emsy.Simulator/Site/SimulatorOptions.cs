namespace Emsy.Simulator.Site;

public sealed record SimulatorOptions
{
    public double BatteryCapacityKwh { get; init; } = 100;
    public double StartStateOfChargePercent { get; init; } = 50;
}
