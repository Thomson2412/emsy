using Emsy.Contracts;
using Emsy.Simulator.Site;

// Simulator: one site model exposed as three separate device APIs (grid meter, BMS, PCS).
// Options can be set in appsettings.json under "Simulator".

var builder = WebApplication.CreateBuilder(args);

var options = builder.Configuration.GetSection("Simulator").Get<SimulatorOptions>() ?? new SimulatorOptions();
builder.Services.AddSingleton(options);
builder.Services.AddSingleton<SiteModel>();
builder.Services.AddSingleton<LoadProfile>();
builder.Services.AddHostedService<SiteClock>();

var app = builder.Build();

app.MapGet(ApiRoutes.GridMeterLoad, (SiteModel site) => new GridLoadDto(site.GridLoadKw));
app.MapGet(ApiRoutes.BmsStateOfCharge, (SiteModel site) => new StateOfChargeDto(site.StateOfChargePercent));
app.MapGet(ApiRoutes.PcsSetpoint, (SiteModel site) => new SetpointDto(site.SetpointKw));
app.MapPut(ApiRoutes.PcsSetpoint, (SetpointDto dto, SiteModel site) =>
{
    site.SetSetpointKw(dto.SetpointKw);
    return Results.NoContent();
});

app.Run();
