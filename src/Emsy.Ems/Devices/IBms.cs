namespace Emsy.Ems.Devices;

public interface IBms
{
    /// <summary>State of Charge in percent, 0 to 100.</summary>
    Task<double> GetStateOfChargePercentAsync(CancellationToken cancellationToken);
}
