namespace Emsy.Contracts;

/// <summary>HTTP routes shared by the EMS (client) and the simulator (server).</summary>
public static class ApiRoutes
{
    public const string GridMeterLoad = "/grid-meter/load";
    public const string BmsStateOfCharge = "/bms/soc";
    public const string PcsSetpoint = "/pcs/setpoint";
}
