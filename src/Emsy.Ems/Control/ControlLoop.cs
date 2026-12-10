using System.Globalization;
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
    /// <summary>One cycle: read grid load, SoC and current setpoint, then send the new setpoint.</summary>
    public async Task RunCycleAsync(CancellationToken cancellationToken)
    {
        var gridLoadTask = gridMeter.GetLoadKwAsync(cancellationToken);
        var stateOfChargeTask = bms.GetStateOfChargePercentAsync(cancellationToken);
        var currentSetpointTask = pcs.GetSetpointKwAsync(cancellationToken);
        await Task.WhenAll(gridLoadTask, stateOfChargeTask, currentSetpointTask);

        var gridLoadKw = gridLoadTask.Result;
        var stateOfChargePercent = stateOfChargeTask.Result;
        var setpointKw = controller.CalculateSetpointKw(gridLoadKw, currentSetpointTask.Result, stateOfChargePercent);

        await pcs.SetSetpointKwAsync(setpointKw, cancellationToken);

        console.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"{DateTime.Now:HH:mm:ss}  grid {gridLoadKw,7:F1} kW  SoC {stateOfChargePercent,5:F1}%  -> setpoint {setpointKw:F1} kW"));
    }

    /// <summary>
    /// Runs a cycle every <see cref="EmsOptions.CycleInterval"/> until cancelled.
    /// The first cycle runs immediately. A failed cycle is reported and the loop continues.
    /// </summary>
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(options.CycleInterval);
        try
        {
            do
            {
                try
                {
                    await RunCycleAsync(cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
                {
                    console.WriteLine($"{DateTime.Now:HH:mm:ss}  cycle failed: {ex.Message}");
                }
            }
            while (await timer.WaitForNextTickAsync(cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Normal shutdown.
        }
    }
}
