using System.Net.Http.Json;
using Emsy.Contracts;

namespace Emsy.Ems.Devices;

/// <summary>Reads the BMS over HTTP.</summary>
public sealed class HttpBms(HttpClient http) : IBms
{
    public async Task<double> GetStateOfChargePercentAsync(CancellationToken cancellationToken)
    {
        var dto = await http.GetFromJsonAsync<StateOfChargeDto>(ApiRoutes.BmsStateOfCharge, cancellationToken);
        return dto?.Percent ?? throw new InvalidOperationException("BMS returned no data.");
    }
}
