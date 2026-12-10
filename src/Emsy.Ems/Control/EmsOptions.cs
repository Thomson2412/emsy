namespace Emsy.Ems.Control;

public sealed record EmsOptions
{
    public double ImportLimitKw { get; init; } = 100;
    public double MaxPcsPowerKw { get; init; } = 100;
    public TimeSpan CycleInterval { get; init; } = TimeSpan.FromSeconds(1);
}
