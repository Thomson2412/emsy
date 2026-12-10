namespace Emsy.Contracts;

/// <summary>Grid load in kW. Import is positive, export is negative.</summary>
public sealed record GridLoadDto(double LoadKw);

/// <summary>State of Charge in percent, 0 to 100.</summary>
public sealed record StateOfChargeDto(double Percent);

/// <summary>PCS setpoint in kW. Positive charges, negative discharges.</summary>
public sealed record SetpointDto(double SetpointKw);
