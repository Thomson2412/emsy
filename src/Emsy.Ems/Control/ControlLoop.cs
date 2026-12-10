using Emsy.Ems.Devices;

namespace Emsy.Ems.Control;

/// <summary>Reads the devices, calculates and sends a setpoint at least once per second.</summary>
public sealed class ControlLoop(
    IGridMeter gridMeter,
    IBms bms,
    IPcs pcs,
    PeakshaveController controller,
    EmsOptions options,
    TextWriter console)
{
    public Task RunCycleAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task RunAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
