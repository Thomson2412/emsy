using Emsy.Ems.Devices;

namespace Emsy.Specs.Support;

/// <summary>In-memory devices so EMS scenarios run without HTTP or a simulator.</summary>
public sealed class FakeGridMeter : IGridMeter
{
    public double LoadKw { get; set; }

    public Task<double> GetLoadKwAsync(CancellationToken cancellationToken) => Task.FromResult(LoadKw);
}

public sealed class FakeBms : IBms
{
    public double StateOfChargePercent { get; set; } = 50;

    public Task<double> GetStateOfChargePercentAsync(CancellationToken cancellationToken) =>
        Task.FromResult(StateOfChargePercent);
}

public sealed class FakePcs : IPcs
{
    private readonly List<double> _sentSetpoints = [];

    public double SetpointKw { get; set; }

    /// <summary>Every setpoint the EMS sent, in order.</summary>
    public IReadOnlyList<double> SentSetpoints
    {
        get { lock (_sentSetpoints) return _sentSetpoints.ToArray(); }
    }

    public Task<double> GetSetpointKwAsync(CancellationToken cancellationToken) => Task.FromResult(SetpointKw);

    public Task SetSetpointKwAsync(double setpointKw, CancellationToken cancellationToken)
    {
        lock (_sentSetpoints) _sentSetpoints.Add(setpointKw);
        SetpointKw = setpointKw;
        return Task.CompletedTask;
    }
}
