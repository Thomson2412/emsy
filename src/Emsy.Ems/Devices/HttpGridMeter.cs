namespace Emsy.Ems.Devices;

/// <summary>Reads the grid meter over HTTP.</summary>
public sealed class HttpGridMeter(HttpClient http) : IGridMeter
{
    public Task<double> GetLoadKwAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
