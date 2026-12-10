# emsy: A battery Energy Management System

> **Full work log:** [RAW.md](RAW.md) is the raw, unedited log of all my work and decisions, written while I worked: notes per day, the requirement drafts and review rounds, and every AI prompt and reply. This README is the summary. For the full reasoning behind any step or decision, refer to RAW.md.

## Summary of the assignment

iwell battery systems run an Energy Management System (EMS) on an on-site computer. The assignment is to build a simplified version of it in C#:

- **Simulate a grid meter** that measures the load at the grid connection in kW (import positive, export negative).
- **Simulate a BMS** that reports the battery's State of Charge (SoC). Bonus: the SoC responds to charging and discharging.
- **Send a peakshave setpoint to the PCS at least once per second**, based on the grid load and the SoC. This is the main output.

Example from the assignment: a customer may import at most 100 kW and starts a 120 kW machine. The EMS sees 120 kW at the grid meter and sends −20 kW to the PCS, so the battery discharges 20 kW and the grid connection stays at 100 kW.

The deliverables are a C# console application that shows the setpoints, and a README covering the process, the trade-offs, and infrastructure and life-cycle management (more than 500 edge devices, at least 5 years of support). The time box is 3 hours. The assignment says it cares more about the process and the trade-offs than about the final product.

## Approach and process

I spent about two thirds of the time on requirements and design, and one third on the dev environment and implementation:

| Day       | Time    | Work                                                                                                           |
| --------- | ------- | -------------------------------------------------------------------------------------------------------------- |
| Mon 07-12 | ~5 min  | Brain dump of goals (MoSCoW), found [Reqnroll](https://reqnroll.net/) as the BDD framework for C#              |
| Tue 08-12 | ~25 min | Read the assignment again, extracted requirements per component                                                |
| Thu 10-12 | ~1h30   | Refined the requirements and component relationships, made the architecture diagrams and the BDD feature files |
| Thu 10-12 | ~40 min | Nix dev environment, project structure, implementation (BDD, one component at a time)                          |
| Thu 10-12 | ~20 min | Reviewed the implementation, wrote this README                                                                 |

My plan, in MoSCoW form:

- **Must have:** documentation of every step of the thought process; requirements extracted from the assignment; BDD feature files for all functional requirements, implemented in C#; an architecture diagram made _before_ implementation; a Nix dev environment; thoughts about infrastructure at scale.
- **Should have:** a BDD test report; quick setup, build and run with Nix.
- **Could have:** deployment to 500 "devices" with Nix.

Every step above is logged in full in [RAW.md](RAW.md), the raw log of all my work and decisions, including every AI prompt and reply. Refer to it for the details behind this summary.

### How I used AI

I used Claude as a reviewer during the requirements phase, and as the main implementer during the implementation phase:

- **Requirements:** I wrote the requirements myself, then asked the AI what was missing, checked its suggestions and decided what to adopt. Three review rounds produced the final requirements below. Examples of what this caught:
  - There was no explicit import limit.
  - The SoC rules were placed in the wrong component.
  - Without feedback, the controller would flip-flop.
- **Implementation:** because of the time box, the AI wrote most of the C# code. It followed the feature files strictly: it wrote the step definitions first, saw them fail, implemented one component, and ran the tests between rounds. It didn't change any feature file. To check that the tests really guard the behaviour, it broke the controller on purpose twice (ignoring the current setpoint, and removing the SoC limits), and the expected scenarios failed both times.

## Requirements

These are the final requirements, after three review rounds.

### Conventions and assumptions

- Power is in kW. Battery power is **positive when charging**, **negative when discharging**.
- Grid load is **positive for import**, **negative for export**.
- **Assumption:** 1 EMS : 1 PCS : 1 BMS : 1 grid meter. In reality a site can have more (for example several battery systems behind one grid meter).
- **Assumption: the battery is behind the grid meter**, so _grid load = site load + battery power_. The assignment doesn't state this. I inferred it from the peakshave example ("the grid connection stays at 100 kW"), which only works if the meter sees the battery.

### Per component

**Power Conversion System (PCS)**

- Accepts a setpoint in kW: positive charges, negative discharges.
- Reports its current setpoint in kW.
- Assumption: it reaches the setpoint immediately (no ramp rate).

**Battery Management System (BMS)**

- Reports the State of Charge in percent, 0 to 100.

**Grid meter**

- Reports the grid load in kW: import positive, export negative.

**Energy Management System (EMS)**

- Sends a setpoint to the PCS at least once per second.
- Each cycle, it reads the grid load (grid meter), the SoC (BMS) and the current setpoint (PCS).
- It removes the battery from the reading: _site load = grid load − current setpoint_.
- It has a configurable max import limit in kW (default 100 kW).
- **Peakshaving:** when the site load is above the import limit, it discharges the excess: _setpoint = −(site load − import limit)_.
- **Assumption, surplus charging:** when the site load is negative (export), it charges with the surplus: _setpoint = −site load_.
- Between 0 and the import limit, the battery is idle (setpoint 0).
- **SoC limits, applied by clamping rather than skipping the cycle:**
  - At 0% the setpoint is never negative.
  - At 100% it is never positive.
- The setpoint is clamped to the max PCS power.

### Simulation

- One simulator process with one _site model_, exposing PCS, BMS and grid meter as separate HTTP interfaces. The EMS only knows those three interfaces.
- In the site model, _grid load = site load + battery power_. The SoC changes with charging and discharging (the bonus requirement) and stays between 0 and 100%.
- The load profile includes a peak above the import limit and a period of export (solar surplus).
- Values the assignment doesn't give: battery capacity 100 kWh, max PCS power 100 kW, start SoC 50%.

### Design and deliverables

- The EMS must be deployable to more than 500 edge devices and supported for at least 5 years.
- The deliverables are a C# console app showing the setpoints, BDD feature files with tests, this README, and source code in Git.
- The time box is 3 hours.

## Design

```mermaid
flowchart LR
    subgraph EMSP["EMS (C# console app)"]
        EMS["EMS control loop"]
    end

    subgraph SIMP["Simulator"]
        GRID["Grid meter"]
        BMS["BMS"]
        PCS["PCS"]
        SITE["Site model"]
        GRID --- SITE
        BMS --- SITE
        PCS --- SITE
    end

    EMS -->|"get grid load"| GRID
    EMS -->|"get SoC"| BMS
    EMS -->|"get / set setpoint"| PCS
```

The EMS is the orchestrator and the only client. The PCS, BMS and grid meter never call each other or the EMS. The physical relationships live only inside the simulator's site model:

- The PCS power changes the SoC.
- The PCS power shows up on the grid meter.

```mermaid
sequenceDiagram
    participant EMS
    participant Grid as Grid meter
    participant BMS
    participant PCS

    loop at least once per second
        EMS->>Grid: get grid load
        EMS->>BMS: get SoC
        EMS->>PCS: get current setpoint
        Note over EMS: calculate peakshave setpoint
        EMS->>PCS: set new setpoint
        Note over EMS: show setpoint on console
    end
```

The diagrams are also in [docs/diagrams/](docs/diagrams/).

### Project structure

```
src/
  Emsy.Contracts/     shared HTTP routes and DTOs, used by both processes
  Emsy.Ems/           EMS console app
    Control/          PeakshaveController (pure calculation), ControlLoop, EmsOptions
    Devices/          IGridMeter, IBms, IPcs and their HTTP clients
  Emsy.Simulator/     simulator web app (minimal API on port 5080)
    Site/             SiteModel combining Pcs, Bms, GridMeter; LoadProfile; SiteClock
tests/
  Emsy.Specs/         Reqnroll + xUnit
    Features/         pcs, bms, grid-meter and ems feature files
    StepDefinitions/  one binding class per feature
    Support/          in-memory fake devices
```

## Decisions

### Process

- **Requirements first.** About two thirds of the time went to requirements and design. In a real project, this is where the discussion should happen, before implementation (not instead of discussion during it). Written requirements keep the discussion short during implementation, and when there's doubt you can look back and see why a decision was made. Now that AI does more of the work than ever, clear requirements also produce better tests and better AI output.
- **BDD with Reqnroll.** Every functional requirement became a Gherkin scenario: 36 scenarios over 4 feature files. The feature files were written before the code and didn't change during implementation.
- **No low-level unit tests.** BDD tests don't replace unit tests; you decide per level where you need them. For a project this size, I decided the scenarios were enough.
- **Architecture diagram before implementation**, so the implementation had a fixed target.

### Architecture

- **An HTTP boundary even though the assignment doesn't ask for one.** Clear interfaces and requirements matter more to me than the implementation behind them, and with AI the HTTP part costs little. In reality the PCS, BMS and grid meter are separate devices, so the boundary is realistic. Good tests and a clear separation of concerns also make it safer to let AI write code.
- **Two processes: EMS and simulator.** The simulator has one site model behind three device APIs.
- **Shared `Emsy.Contracts` project.** The routes and DTOs are defined once and used by both processes, like a lightweight version of gRPC's shared interface definition. In production, this is where gRPC or the device's own protocol (for example Modbus) would come in.
- **The EMS reads the current setpoint from the PCS** (GET) instead of remembering what it last sent. A real PCS doesn't always reach its setpoint, so reading it back is more robust.
- **Feedback-aware control.** Because the meter sees the battery, the EMS first calculates the site load without the battery. Without this, at 100 kW on the grid it would send 0, the grid would jump back to 120 kW, and the setpoint would flip every second.
- **Device interfaces (`IGridMeter`, `IBms`, `IPcs`).** The EMS depends only on interfaces, so the tests use in-memory fakes and the HTTP clients can be swapped for gRPC or Modbus without touching the control logic.
- **`PeakshaveController` is a pure function, separate from the `ControlLoop`.** All peakshave rules are testable without timing or I/O. The loop only handles timing, I/O and the console.
- **The SoC rules live in the EMS, not the PCS.** Only the EMS reads the BMS. A real PCS/BMS also has its own hardware protection, which gives defence in depth.

### Tooling

- **.NET 10 (current LTS)**, which fits a product that needs at least 5 years of support.
- **Nix flake + direnv** for a reproducible dev environment with the SDK pinned by `flake.lock`. `nixos-unstable` and support for Linux and macOS on x86 and ARM are fine for this assignment; for a real product I'd review both, e.g. by pinning to a release branch.
- **Reqnroll with xUnit v2.** xUnit is the most common .NET test runner, and v2 is what Reqnroll's main xUnit package targets.
- **One test project (`Emsy.Specs`) for all components.** It's fine at this size, but I wouldn't do it in a larger real project; there I'd split the tests per component.
- **Warnings are treated as errors** for every project (set once in [Directory.Build.props](Directory.Build.props)). A problem should fail the build as early as possible rather than pile up as warnings.
- **No BDD test report.** It was a should-have in my plan, but I dropped it for lack of time. `dotnet test` shows the results in the terminal.
- **C# isn't my main language**, so I let the AI make most of the language-level choices. I reviewed them afterwards and agree with them.

### Trade-offs and known simplifications

- **Surplus-only charging.** The battery only charges from exported power, so after a peak it doesn't recharge from the grid. A real EMS would recharge within the import limit, for example at night.
- **Failure handling was out of scope, but the AI implemented a minimal version anyway.** My requirements left it out on purpose. During implementation, the AI still added basic handling: if a device can't be read, that cycle is skipped and `cycle failed: …` is printed, and the loop keeps running instead of crashing. It also added an 800 ms HTTP timeout, so a hanging device can't stall the 1-second loop. No scenario covers this behaviour. A real EMS needs a deliberate strategy, such as falling back to a safe setpoint (0) and raising an alarm.
- **One-second lag after load changes.** With 1 Hz control, the grid briefly shows the old battery power after a load change (e.g. 85 kW for one cycle after a peak gets smaller).
- **Simple physics.** There's no ramp rate and no conversion losses. A full or empty battery still "moves" power in the simulator; the EMS's SoC rules prevent this in practice.
- **Time scaling in the simulator.** One real second counts as one minute of battery energy (`TimeScale` = 60), so the SoC changes visibly during a short demo.
- **The HTTP layer has no automated tests.** The endpoints and HTTP clients were checked by running both processes against each other, not by tests. This should be tested in a real product

## Infrastructure and life-cycle management

For 500+ edge devices and 5 years of support, I would rely heavily on Nix and NixOS:

- **Software updates and OS patching:** NixOS on every device, installed with nixos-anywhere. Nix is declarative and reproducible, and a configuration can be rolled out remotely, which gives one update mechanism for both the EMS and the operating system.
- **Observability:** a Grafana dashboard whose main page only signals when there is an anomaly, so the support team sees the few devices that need attention rather than 500 that don't.
- **Security:** Nebula as the VPN between the devices and the back office, with key management also done declaratively, using SOPS for the secrets.

## Running the program

### Requirements

- With Nix and direnv: run `direnv allow` once in the project folder; after that, the dev shell (with the .NET 10 SDK) loads automatically.
- With Nix only: run `nix develop`.
- Without Nix: install the .NET 10 SDK.

### Start

Run the simulator and the EMS in two terminals:

```sh
dotnet run --project src/Emsy.Simulator   # terminal 1, listens on http://localhost:5080
dotnet run --project src/Emsy.Ems         # terminal 2, Ctrl+C to stop
```

The EMS prints one line per cycle with the grid load, the SoC and the setpoint sent to the PCS. The simulator's load profile repeats every minute: normal use, a peak above the limit, a smaller peak, a quiet period, then solar export. Example output during the peak and the export:

```
10:38:50  grid    60.0 kW  SoC  50.0%  -> setpoint 0.0 kW
10:38:51  grid   130.0 kW  SoC  50.0%  -> setpoint -30.0 kW     peak starts
10:38:52  grid   100.0 kW  SoC  49.5%  -> setpoint -30.0 kW     grid held at the 100 kW limit
...
10:39:26  grid   -40.0 kW  SoC  40.0%  -> setpoint 40.0 kW      solar export starts
10:39:27  grid     0.0 kW  SoC  40.7%  -> setpoint 40.0 kW      export absorbed by the battery
```

### Configuration

The EMS reads environment variables, all optional:

| Variable                | Default                 |
| ----------------------- | ----------------------- |
| `EMSY_SIMULATOR_URL`    | `http://localhost:5080` |
| `EMSY_IMPORT_LIMIT_KW`  | `100`                   |
| `EMSY_MAX_PCS_POWER_KW` | `100`                   |

The simulator reads `BatteryCapacityKwh`, `StartStateOfChargePercent` and `TimeScale` from the `Simulator` section in [appsettings.json](src/Emsy.Simulator/appsettings.json).

## Testing

```sh
dotnet test
```

This runs all 36 scenarios. The "EMS runs for 5 seconds" scenario uses the real clock, so the run takes about 5 seconds.

To run one feature, filter on its class, which is named after the `Feature:` title:

```sh
dotnet test --filter "FullyQualifiedName~EnergyManagementSystemEMSFeature"
dotnet test --filter "FullyQualifiedName~BatteryManagementSystemBMSFeature"
dotnet test --filter "FullyQualifiedName~PowerConversionSystemPCSFeature"
dotnet test --filter "FullyQualifiedName~GridMeterFeature"
```

To run one scenario, use `dotnet test --filter "DisplayName~Discharge the import above the limit"`. To list all scenarios, use `dotnet test --list-tests`, and to see every Given/When/Then step, add `--logger "console;verbosity=detailed"`.

## Reflection

I like the way I worked on the requirements: they're a good basis for discussion and for the architecture design. Because of the time constraint, I let the AI take the wheel for most of the implementation, and I didn't like that as much. It creates a large review burden, and that review is taxing. If I did this again, I'd split the implementation more 50/50 between me and the AI.
I'm wondering if the decision to have the battery be part of the grid was the right option. Also, I'm wondering if the use of http was the right choice for this assignment, just to make a point about clear interfaces and separation of concerns
