using System.Net.Http.Json;
using Emsy.Contracts;

namespace Emsy.Ems.Devices;

/// <summary>Reads and writes the PCS setpoint over HTTP.</summary>
public sealed class HttpPcs(HttpClient http) : IPcs
{
    public async Task<double> GetSetpointKwAsync(CancellationToken cancellationToken)
    {
        var dto = await http.GetFromJsonAsync<SetpointDto>(ApiRoutes.PcsSetpoint, cancellationToken);
        return dto?.SetpointKw ?? throw new InvalidOperationException("PCS returned no data.");
    }

    public async Task SetSetpointKwAsync(double setpointKw, CancellationToken cancellationToken)
    {
        using var response = await http.PutAsJsonAsync(ApiRoutes.PcsSetpoint, new SetpointDto(setpointKw), cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
