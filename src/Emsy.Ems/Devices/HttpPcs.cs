namespace Emsy.Ems.Devices;

/// <summary>Reads and writes the PCS setpoint over HTTP.</summary>
public sealed class HttpPcs(HttpClient http) : IPcs
{
    public Task<double> GetSetpointKwAsync(CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task SetSetpointKwAsync(double setpointKw, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
