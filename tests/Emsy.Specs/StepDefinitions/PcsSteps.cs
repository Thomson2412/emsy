using Emsy.Simulator.Site;

namespace Emsy.Specs.StepDefinitions;

[Binding]
[Scope(Feature = "Power Conversion System (PCS)")]
public sealed class PcsSteps
{
    private SiteModel _site = null!;

    [Given("a PCS")]
    public void GivenAPcs() => _site = new SiteModel(new SimulatorOptions());

    [Given("a PCS with a setpoint of {double} kW")]
    public void GivenAPcsWithASetpointOf(double setpointKw)
    {
        GivenAPcs();
        _site.SetSetpointKw(setpointKw);
    }

    [When("the setpoint is set to {double} kW")]
    public void WhenTheSetpointIsSetTo(double setpointKw) => _site.SetSetpointKw(setpointKw);

    [Then("the current setpoint is {double} kW")]
    public void ThenTheCurrentSetpointIs(double expectedKw) => Assert.Equal(expectedKw, _site.SetpointKw);

    [Then("the battery is {word}")]
    public void ThenTheBatteryIs(string expectedState) =>
        Assert.Equal(Enum.Parse<BatteryState>(expectedState, ignoreCase: true), _site.BatteryState);
}
