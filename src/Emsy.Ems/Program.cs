using System.Globalization;
using Emsy.Ems.Control;
using Emsy.Ems.Devices;

// EMS console app: wires the HTTP device clients to the control loop
// and shows every setpoint sent to the PCS.
//
// Configuration (environment variables, all optional):
//   EMSY_SIMULATOR_URL      default http://localhost:5080
//   EMSY_IMPORT_LIMIT_KW    default 100
//   EMSY_MAX_PCS_POWER_KW   default 100

var simulatorUrl = Environment.GetEnvironmentVariable("EMSY_SIMULATOR_URL") ?? "http://localhost:5080";
var defaults = new EmsOptions();
var options = defaults with
{
    ImportLimitKw = ReadDouble("EMSY_IMPORT_LIMIT_KW", defaults.ImportLimitKw),
    MaxPcsPowerKw = ReadDouble("EMSY_MAX_PCS_POWER_KW", defaults.MaxPcsPowerKw),
};

// Timeout below the cycle interval, so a hanging device cannot stall the loop.
using var http = new HttpClient { BaseAddress = new Uri(simulatorUrl), Timeout = TimeSpan.FromMilliseconds(800) };

var loop = new ControlLoop(
    new HttpGridMeter(http),
    new HttpBms(http),
    new HttpPcs(http),
    new PeakshaveController(options),
    options,
    Console.Out);

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

Console.WriteLine(string.Create(
    CultureInfo.InvariantCulture,
    $"Emsy EMS - simulator {simulatorUrl}, import limit {options.ImportLimitKw} kW, max PCS power {options.MaxPcsPowerKw} kW. Ctrl+C to stop."));

await loop.RunAsync(cts.Token);

static double ReadDouble(string name, double fallback) =>
    Environment.GetEnvironmentVariable(name) is { } value
        ? double.Parse(value, CultureInfo.InvariantCulture)
        : fallback;
