using Emsy.Contracts;

// Simulator: one site model exposed as three separate device APIs (grid meter, BMS, PCS).
// TODO: register SiteModel, advance it over time with the LoadProfile, wire the endpoints.

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet(ApiRoutes.GridMeterLoad, () => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapGet(ApiRoutes.BmsStateOfCharge, () => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapGet(ApiRoutes.PcsSetpoint, () => Results.StatusCode(StatusCodes.Status501NotImplemented));
app.MapPut(ApiRoutes.PcsSetpoint, (SetpointDto _) => Results.StatusCode(StatusCodes.Status501NotImplemented));

app.Run();
