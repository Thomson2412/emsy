using Emsy.Simulator.Site;

namespace Emsy.Specs.StepDefinitions;

[Binding]
[Scope(Feature = "Battery Management System (BMS)")]
public sealed class BmsSteps
{
    private const double Tolerance = 1e-9;

    private double _capacityKwh;
    private SiteModel _site = null!;

    [Given("a battery with a capacity of {double} kWh")]
    public void GivenABatteryWithACapacityOf(double capacityKwh) => _capacityKwh = capacityKwh;

    [Given("the State of Charge is {double}%")]
    public void GivenTheStateOfChargeIs(double percent) =>
        _site = new SiteModel(new SimulatorOptions
        {
            BatteryCapacityKwh = _capacityKwh,
            StartStateOfChargePercent = percent,
        });

    [When("the PCS runs at {double} kW for {int} seconds")]
    public void WhenThePcsRunsAtForSeconds(double setpointKw, int seconds)
    {
        _site.SetSetpointKw(setpointKw);
        _site.Advance(TimeSpan.FromSeconds(seconds));
    }

    [Then("the BMS reports a State of Charge of {double}%")]
    public void ThenTheBmsReportsAStateOfChargeOf(double expectedPercent) =>
        Assert.Equal(expectedPercent, _site.StateOfChargePercent, Tolerance);
}
