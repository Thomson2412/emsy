namespace Emsy.Ems.Devices;

public interface IPcs
{
    /// <summary>Current setpoint in kW. Positive charges, negative discharges.</summary>
    Task<double> GetSetpointKwAsync(CancellationToken cancellationToken);

    Task SetSetpointKwAsync(double setpointKw, CancellationToken cancellationToken);
}
