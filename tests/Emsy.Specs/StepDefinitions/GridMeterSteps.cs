using Emsy.Simulator.Site;

namespace Emsy.Specs.StepDefinitions;

[Binding]
[Scope(Feature = "Grid meter")]
public sealed class GridMeterSteps
{
    private readonly SiteModel _site = new(new SimulatorOptions());

    [Given("the site load is {double} kW")]
    public void GivenTheSiteLoadIs(double siteLoadKw) => _site.SiteLoadKw = siteLoadKw;

    [Given("the PCS setpoint is {double} kW")]
    public void GivenThePcsSetpointIs(double setpointKw) => _site.SetSetpointKw(setpointKw);

    [Then("the grid meter reports {double} kW")]
    public void ThenTheGridMeterReports(double expectedKw) => Assert.Equal(expectedKw, _site.GridLoadKw);
}
