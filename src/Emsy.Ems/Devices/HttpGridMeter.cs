using System.Net.Http.Json;
using Emsy.Contracts;

namespace Emsy.Ems.Devices;

/// <summary>Reads the grid meter over HTTP.</summary>
public sealed class HttpGridMeter(HttpClient http) : IGridMeter
{
    public async Task<double> GetLoadKwAsync(CancellationToken cancellationToken)
    {
        var dto = await http.GetFromJsonAsync<GridLoadDto>(ApiRoutes.GridMeterLoad, cancellationToken);
        return dto?.LoadKw ?? throw new InvalidOperationException("Grid meter returned no data.");
    }
}
