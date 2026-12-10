namespace Emsy.Ems.Devices;

public interface IGridMeter
{
    /// <summary>Grid load in kW. Import is positive, export is negative.</summary>
    Task<double> GetLoadKwAsync(CancellationToken cancellationToken);
}
