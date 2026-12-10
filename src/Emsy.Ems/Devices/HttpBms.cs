namespace Emsy.Ems.Devices;

/// <summary>Reads the BMS over HTTP.</summary>
public sealed class HttpBms(HttpClient http) : IBms
{
    public Task<double> GetStateOfChargePercentAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
