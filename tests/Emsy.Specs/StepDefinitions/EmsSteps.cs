using System.Globalization;
using System.Text.RegularExpressions;
using Emsy.Ems.Control;
using Emsy.Specs.Support;

namespace Emsy.Specs.StepDefinitions;

[Binding]
[Scope(Feature = "Energy Management System (EMS)")]
public sealed partial class EmsSteps
{
    private readonly FakeGridMeter _gridMeter = new();
    private readonly FakeBms _bms = new();
    private readonly FakePcs _pcs = new();
    private readonly StringWriter _console = new();
    private EmsOptions _options = new();

    private ControlLoop CreateControlLoop() =>
        new(_gridMeter, _bms, _pcs, new PeakshaveController(_options), _options, _console);

    [Given("the import limit is {double} kW")]
    public void GivenTheImportLimitIs(double kw) => _options = _options with { ImportLimitKw = kw };

    [Given("the max PCS power is {double} kW")]
    public void GivenTheMaxPcsPowerIs(double kw) => _options = _options with { MaxPcsPowerKw = kw };

    [Given("the grid load is {double} kW")]
    public void GivenTheGridLoadIs(double kw) => _gridMeter.LoadKw = kw;

    [Given("the current setpoint is {double} kW")]
    public void GivenTheCurrentSetpointIs(double kw) => _pcs.SetpointKw = kw;

    [Given("the State of Charge is {double}%")]
    public void GivenTheStateOfChargeIs(double percent) => _bms.StateOfChargePercent = percent;

    [When("the EMS runs a control cycle")]
    public Task WhenTheEmsRunsAControlCycle() => CreateControlLoop().RunCycleAsync(CancellationToken.None);

    [When("the EMS runs for {int} seconds")]
    public async Task WhenTheEmsRunsForSeconds(int seconds)
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(seconds));
        await CreateControlLoop().RunAsync(cts.Token);
    }

    [Then("the setpoint sent to the PCS is {double} kW")]
    public void ThenTheSetpointSentToThePcsIs(double expectedKw)
    {
        var sent = Assert.Single(_pcs.SentSetpoints);
        Assert.Equal(expectedKw, sent);
    }

    [Then("at least {int} setpoints are sent to the PCS")]
    public void ThenAtLeastSetpointsAreSentToThePcs(int expectedMinimum) =>
        Assert.True(
            _pcs.SentSetpoints.Count >= expectedMinimum,
            $"Expected at least {expectedMinimum} setpoints, but {_pcs.SentSetpoints.Count} were sent.");

    [Then("the console shows a setpoint of {double} kW")]
    public void ThenTheConsoleShowsASetpointOf(double expectedKw)
    {
        var output = _console.ToString();
        var match = SetpointInOutput().Match(output);
        Assert.True(match.Success, $"No setpoint found in console output: '{output}'");
        Assert.Equal(expectedKw, double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture));
    }

    [GeneratedRegex(@"setpoint (-?\d+(?:\.\d+)?) kW")]
    private static partial Regex SetpointInOutput();
}
