Monday 07-12-2026 ~ 5min

First start with a brain dump in somewhat MoSCoW

- Must have
  - [x] Good documentation of thought process (every step)
    - [x] Requirements extracted from assignment
  - [x] BDD feature files of all (functional) requirements
  - [x] BDD Implemented in C#
  - [x] Diagram of proposed architecture (Before implementation)
    - [x] Dev env with nix
  - [x] Think about infrastructure at scale
- Should have
  - [ ] BDD test report
  - [x] Quick setup, build and deploy off application, with nix
- Could have
  - [ ] Deployment on 500 "devices" with nix ofc ;)

Found https://reqnroll.net/ as BDD framework for C#

Tuesday 08-12-2026 ~25min

Create repo on github

Go trough assignment again, read carefully and try to extract requirements and compose the feature files

Requirement per component:

- Power Conversion System (PCS)
  - Charges
  - Discharge
  - Setpoint can be set in kW
    - Can be positive or negative
- Battery Management System (BMS)
  - Reports state of charge in percentage
    - Minimum is 0
    - Maximum is 100
- Grid meter
  - Reports grid load in kW
  - Reports import (usage) from the grid as a positive value
  - Reports export to the grid as a negative value
- Energy Management System (EMS)
  - Creates and set setpoint on PCS based on Grid meter and BMS SoC
    - When kW request is higher than grid supply deliver remaining request from battery (peakshave)
    - When kW request is lower than grid supply deliver remaining to battery (not clear)

thursday 10-12-2026 ~1h30min

Continue defining requirements

Simulation requirements:

- Simulate a grid meter component
- Simulate a BMS component
  - SoC based on charging and discharging
- Send peakshave set point to PCS every second

Design requirements

- Requirement: EMS needs to be scalable to e.g. 500 edge devices at customer
- Decisions: Have a clear and simple control plane with status reporting
- Design requirements below are based on assumptions
  - Assumption: Components (EMS, PCS, BMS, Grid meter) are independent and can run on different systems
    - Requirement: Design needs to have IPC
    - Decision: Use REST API for now (maybe sockets if HTTP overhead would become a problem). Ideally use gRPC for a shared interface definition

AI Prompt: Looking at the requirements, and the assignment document. Do you see any requirement that is missed?
Reply:
Mostly covered, but I'd add these.

Functional gaps

The import limit itself. The assignment's example is "not allowed to import more than 100 kW". Your notes say "when kW request is higher than grid supply", but the real trigger is a configured grid import limit, not grid supply. Make it an explicit requirement, e.g. "EMS has a configurable max import limit in kW."

The setpoint must respect SoC. The setpoint has to be "based on import and export load and State of Charge". You record SoC as 0–100, but not what it does to the setpoint:

Don't discharge when SoC is at 0%.
Don't charge when SoC is at 100%.
Possibly keep a reserve band so you're not running right at the edges.
Export behaviour. You marked this "not clear". The assignment asks for a setpoint "based on import and export load" but never says what to do on export. Pick a behaviour, write it down as an assumption, and give it a feature file. Two obvious options:

Charge from the surplus when the grid meter is negative.
Add an export limit that mirrors the import limit.
The grid meter has to see the battery. After the battery discharges 20 kW, the meter in the example reads 100 kW, not 120. So:

The simulation should calculate grid = site load + battery power.
The controller then has to take its current setpoint into account: new = current + (limit − measured). If it recomputes from the raw reading each time, at 100 kW it decides to send 0, the grid jumps back to 120, and the setpoint flips every second.
This matters for the main output they care about, so it's worth a BDD scenario.

"At least once every second". Your note says "every second". Small point, but the requirement is a minimum rate (≥1 Hz), not an exact one.

Values the SoC bonus needs. For SoC to respond to charging and discharging, you need a battery capacity in kWh and probably a maximum PCS power in kW, so setpoints get clamped. Neither is given, so list them as assumptions.

Missing deliverables

A C# console app that shows the setpoints sent to the PCS. Your notes have "BDD implemented in C#" but not the app or its console output.

The required README contents:

your implementation process
trade-offs of the solution
your thoughts on infrastructure and life-cycle management
Your RAW.md covers the process part.

Life-cycle scope. You have "think about infrastructure at scale", but the assignment also asks for 5 years of support. It names software updates, OS patching, observability and security as topics. Your Nix angle fits updates and patching well; add observability and security explicitly.

Submission. Git or a zip, delivered at least one day before the interview.

Constraints and evaluation criteria

The 3-hour time box. You're already logging time, which is good, but list it as a constraint. Your IPC/REST assumption (every component as a separate process) isn't in the assignment and could eat a lot of those 3 hours. In-process interfaces plus a note on how they'd become separate services later may be the better trade-off to document.
What they grade. They grade code quality, test quality and organisation as well as functionality. That supports your BDD plan; say so explicitly.
Typo in RAW.md: the dates say 2016 instead of 2026. Also, both Monday and Tuesday are dated 07-12; Tuesday was 08-12.

New requirements after AI check:

Requirement per component:

- Power Conversion System (PCS)
  - Charges
  - Discharge
  - Setpoint can be set in kW
    - Can be positive or negative
  - Don't discharge when SoC is at 0%
  - Don't charge when SoC is at 100%
- Battery Management System (BMS)
  - Reports state of charge in percentage
    - Minimum is 0
    - Maximum is 100
- Grid meter
  - Reports grid load in kW
  - Reports import (usage) from the grid as a positive value
  - Reports export to the grid as a negative value
- Energy Management System (EMS)
  - Creates and set setpoint on PCS based on Grid meter and BMS SoC
  - EMS has a configurable max import limit in kW
    - When kW request is higher than grid supply deliver remaining request from battery (peakshave)
    - Assumption: When kW request is lower than grid supply deliver remaining to battery (not clear)
      - Charge from the surplus when the grid meter is negative

Simulation requirements:

- Simulate a grid meter component
- Simulate a BMS component
  - SoC based on charging and discharging
- Send peakshave set point to PCS every second

Design requirements

- Requirement: EMS needs to be scalable to e.g. 500 edge devices at customer
- Decisions: Have a clear and simple control plane with status reporting
- Design requirements below are based on assumptions
  - Assumption: Components (EMS, PCS, BMS, Grid meter) are independent and can run on different systems
    - Requirement: Design needs to have IPC
    - Decision: Use REST API for now (maybe sockets if HTTP overhead would become a problem). Ideally use gRPC for a shared interface definition

Decision: Even though it is not a requirement form the assignment I will still try to create a http boundary and have a clear interfaces. To me at least having clear interfaces and requirements feels more important than the actual implementation and having http does not feel like a big effort with AI (maybe I'll regret this later). Having good test and clear separation of concerns also allows you to use AI more carelessly.

Brain dump about component relationship
EMS seems the orchestrator in this, it takes in all the values and makes decisions on this, so
EMS <- BMS get SoC (1 to many IRL) will assume 1 to 1 in assignment
EMS -> PCS EMS set set point based on grid and SoC
EMS -> Grid meter get current load of grid

AI prompt: can you check this relationship braindump
Reply:
Your core picture is right: the EMS is the orchestrator, and in the real system it's the only component that talks to the others. A few things to tighten.

1.  The arrows mean different things. EMS <- BMS shows which way the data flows, but EMS -> Grid meter shows who makes the call. Pick one convention before you draw the architecture diagram. With your HTTP decision, "who calls whom" is the more useful one, and it gives a clean picture:

               ┌──────────── EMS (only client, control loop ≥1 Hz) ────────────┐
               │ GET SoC              │ GET load               │ PUT setpoint   │
               ▼                      ▼                        ▼
              BMS                Grid meter                   PCS

    The PCS, BMS and grid meter never call each other or the EMS; they're just servers. That's simple to test and to reason about.

2.  The relationships that make the simulation work are missing. In the real world, the links below exist through physics, not software. Your simulation has to model them:

PCS → battery → BMS: charging and discharging changes the SoC (your bonus requirement).
PCS → grid meter: the grid reading is the site load plus the battery's power. This is the feedback loop from my previous reply.
If BMS, PCS and grid meter are independent HTTP services, these links turn into hidden coupling: the BMS simulator would have to poll the PCS, and so would the grid meter simulator. My suggestion is a single simulated "site" model that owns the load profile, battery energy and actual PCS power. Then the PCS, BMS and grid meter endpoints are thin interfaces over that model. The EMS still only sees three separate interfaces, so the boundaries stay real, and the simulation doesn't turn into a distributed system.

3. The SoC rules are in the wrong component. You put "Don't discharge at 0%" and "Don't charge at 100%" under the PCS. In your relationship model, though, the PCS never sees the SoC; only the EMS reads the BMS. So either:

move the rules to the EMS (fits the assignment: the setpoint is "based on … State of Charge"), or
add a PCS → BMS link.
I'd move them to the EMS. A real PCS/BMS also has its own hardware protection, and you could mention that in the README as defence in depth.

4. The EMS needs to know its current setpoint. Feedback-aware control (new = current + (limit − measured)) needs the battery's current power. It can come from either:

the EMS remembering the last setpoint it sent (enough for the assignment), or
EMS -> PCS: GET actual power. A real PCS doesn't always reach its setpoint because of ramp rates and power limits.
Either way, write down which one you chose.

5. Cardinality.

"BMS 1-to-many IRL" is worth questioning. Usually there's one BMS per battery system, with many modules or racks behind it. The bigger many-to-one in practice is several battery systems (and EMSs) behind one grid meter at a site. That brings in a coordination problem, which could be a good point for the scale section of your README.
Assuming 1:1:1:1 for the assignment is the right call. Just don't build for "many" now. 6. HTTP adds a requirement: failure behaviour. Once these are network calls, you have to decide what the EMS does when the grid meter or BMS doesn't answer, or answers late. A typical safe default is setpoint 0 (stop charging and discharging) plus a logged alarm. That's a nice BDD scenario, and it shows "observability and security" thinking.

Leftovers in the updated requirements:

The EMS bullets still say "higher than grid supply"; it should be "above the import limit".
"(not clear)" is still there even though you've now made that assumption.
The simulation section still says "every second" instead of "at least once per second".
"form" should be "from" in your Decision paragraph.
The dates still say 2016, and the Tuesday date is still 07-12.

My best friend claude brings up some good point that needs changing

- We need a simulating component that is decoupled form the other component
  - Implement that using HTTP, we can ignore those interfaces in the EMS
- I put the SoC requirements in the wrong place, will move them to EMS
- Might have taken a wrong assumption on BMS relation ship. Will assume 1 to 1 for everything in assignment
- Let's do a get call from EMS to PCS to get current setpoint

Updated requirements

Requirement per component:

- Power Conversion System (PCS)
  - Charges
  - Discharge
  - Setpoint can be set in kW
    - Can be positive or negative
- Battery Management System (BMS)
  - Reports state of charge in percentage
    - Minimum is 0
    - Maximum is 100
- Grid meter
  - Reports grid load in kW
  - Reports import (usage) from the grid as a positive value
  - Reports export to the grid as a negative value
- Energy Management System (EMS)
  - Creates and set setpoint on PCS based on Grid meter and BMS SoC
    - Don't discharge when SoC is at 0%
    - Don't charge when SoC is at 100%
  - EMS has a configurable max import limit in kW
    - When kW request is above the import limit grid supply deliver remaining request from battery (peakshave)
    - Assumption: When kW request is lower than grid supply deliver remaining to battery
      - Charge from the surplus when the grid meter is negative

Simulation requirements:

- Simulate a grid meter component
- Simulate a BMS component
  - SoC based on charging and discharging
- Send peakshave set point to PCS every second

Design requirements

- Requirement: EMS needs to be scalable to e.g. 500 edge devices at customer
- Decisions: Have a clear and simple control plane with status reporting
- Design requirements below are based on assumptions
  - Assumption: Components (EMS, PCS, BMS, Grid meter) are independent and can run on different systems
    - Requirement: Design needs to have IPC
    - Decision: Use REST API for now (maybe sockets if HTTP overhead would become a problem). Ideally use gRPC for a shared interface definition

AI Prompt: One last check on the last requirements
Reply:
Much better: the SoC rules now sit with the EMS, the 1:1 assumption is clear, and you've added the GET to the PCS. A few things still don't match your decisions.

Fix before writing feature files

The peakshave sentence is garbled. It reads "kW request is above the import limit grid supply deliver remaining request". Also, the EMS doesn't get a "kW request"; it reads a grid load. Suggested wording: "When grid import is above the import limit, discharge by the excess."

Your export assumption says two different things.

The parent bullet ("lower than grid supply → deliver remaining to battery") means charging from the grid whenever import is below the limit.
The child bullet means charging only from solar surplus when the meter is negative.
Pick one. The surplus version is simpler and matches the assignment's solar example. Also state what happens between 0 and the limit: idle, setpoint 0.

The GET-current-setpoint decision isn't in the requirements yet.

The PCS needs "Reports its current setpoint/power".
The EMS needs to compute the new setpoint from the current setpoint plus the measured grid load. Without that, the setpoint flips every second, and that bug is in the output they grade.
Clamp rather than refuse. "Don't discharge at 0%" should mean the setpoint is clamped to at least 0. Then at 0% SoC with a peak, the EMS sends 0 and doesn't skip the cycle. Same at 100%: clamped to at most 0. This is easy to state in BDD scenarios.

Simulation section doesn't reflect your new decision

It still lists only the grid meter and BMS. Add:
A simulated PCS that accepts and reports the setpoint.
A site model: grid reading = site load + battery power.
A load profile with a peak above the limit and a period of export, so the console output actually shows peakshaving and charging.
Assumed values: battery capacity (kWh) and max PCS power (kW). The SoC bonus needs the capacity, and the max power is for clamping.
"Send peakshave setpoint every second" is in the wrong section. It's an EMS requirement, not a simulation one, and it should say "at least once per second".
Design section is now stale

"Components (EMS, PCS, BMS, Grid meter) are independent and can run on different systems" no longer matches. You've decided on two processes: the EMS and one simulator that exposes PCS/BMS/grid meter endpoints. Update the assumption.
Failure behaviour is still undecided. HTTP makes this real: what does the EMS do when a read fails? Even "out of scope, would be setpoint 0 + alarm" is fine, as long as you write it down.
Still not in the list (from the first check)

The console app has to show the setpoints, and the README has to cover process, trade-offs and life-cycle (updates, OS patching, observability, security, 5-year support). They may live in your Must-haves, but they aren't in the requirements.
Typos: "decoupled form" should be "from", and "Creates and set setpoint" should be "Creates and sets the setpoint".

Once 1–5 are fixed, the requirements are solid enough to write feature files and draw the diagram.

AI Prompt: Can you give me the new requirements with the fixes tou propose?
Reply:
Here's the rewritten section, ready to paste into RAW.md. Where you hadn't decided yet, I picked an option and labelled it Assumption or Decision: surplus-only charging, the example values, and the failure behaviour. Change them if you see it differently.

Requirements (v3, after AI checks)

Conventions

- Power in kW, battery power is positive when charging, negative when discharging
- Grid load is positive for import, negative for export
- Assumption: 1 EMS : 1 PCS : 1 BMS : 1 grid meter for this assignment

Requirement per component:

- Power Conversion System (PCS)
  - Accepts a setpoint in kW
    - Positive setpoint charges the battery
    - Negative setpoint discharges the battery
  - Reports its current setpoint in kW
  - Assumption: the PCS reaches its setpoint immediately (no ramp rate)
- Battery Management System (BMS)
  - Reports State of Charge (SoC) in percent
    - Minimum is 0, maximum is 100
- Grid meter
  - Reports grid load in kW
    - Import (usage) from the grid is positive
    - Export to the grid is negative
- Energy Management System (EMS)
  - Sends a setpoint to the PCS at least once per second
  - Each cycle the EMS reads grid load (grid meter), SoC (BMS) and current setpoint (PCS)
  - Calculates site load without battery: site load = grid load - current setpoint
  - Has a configurable max import limit in kW (example: 100 kW)
  - Peakshaving: when site load is above the import limit, discharge by the excess
    - setpoint = -(site load - import limit)
  - Assumption: charge only from surplus; when site load is negative (export), charge with the surplus
    - setpoint = -site load
  - When site load is between 0 and the import limit, the battery is idle (setpoint = 0)
  - SoC limits (clamp, don't skip the cycle):
    - SoC at 0%: setpoint is never negative (no discharging)
    - SoC at 100%: setpoint is never positive (no charging)
  - Setpoint is clamped to the max PCS power
  - Shows every setpoint sent to the PCS on the console
  - Decision: when the grid meter, BMS or PCS can't be read, send setpoint 0 and log an alarm (may stay out of scope; then document as such)

Simulation requirements:

- One simulator process with one site model, exposing PCS, BMS and grid meter as separate HTTP interfaces
  - The EMS only knows the three interfaces, not the site model
- Site model
  - Grid load = site load + battery power (PCS setpoint)
  - SoC changes with charging and discharging over time (bonus)
    - SoC is limited to 0–100%
  - Site load follows a load profile that includes:
    - a peak above the import limit (shows peakshaving)
    - a period of export, e.g. solar surplus (shows charging)
- Assumptions (values not given in the assignment)
  - Battery capacity: e.g. 100 kWh
  - Max PCS power: e.g. 100 kW charge/discharge
  - Start SoC: e.g. 50%

Design requirements

- Requirement: EMS must be deployable to 500+ edge devices and supported for at least 5 years
- Decision: clear and simple control plane with status reporting
- Decision: two processes, EMS and simulator, communicating over HTTP (REST)
  - Reason: clear interfaces and testable boundaries; in reality PCS/BMS/grid meter are separate devices
  - Future: gRPC for a shared interface definition, or the device's own protocol (e.g. Modbus) in production
- Decision: the EMS reads the current setpoint from the PCS (GET) instead of remembering the last one it sent

Deliverables

- C# console application showing at least the setpoints sent to the PCS
- BDD feature files + Reqnroll tests for the functional requirements
- README with:
  - Implementation process
  - Trade-offs
  - Infrastructure and life-cycle management: software updates, OS patching, observability, security, 5-year support
- Source code in Git, delivered at least 1 day before the interview

Constraints

- Time box: 3 hours
- Graded on functionality, code and test quality, organisation, insight into decisions, infrastructure thinking
  Two notes:

Why calculate site load first. Working out the site load (grid load minus the current setpoint) and then the setpoint from it handles the feedback loop. It also makes each rule a single formula, so every bullet in the EMS section maps directly to a BDD scenario.
"Surplus only" leaves the battery empty. With surplus-only charging, the battery never recharges from the grid after a peak. That's fine as long as you name it in the README trade-offs.

Redefined requirements:  
Requirements (v3, after AI checks, after me checking AI)

Conventions

- Power in kW, battery power is positive when charging, negative when discharging
- Grid load is positive for import, negative for export
- Assumption: 1 EMS : 1 PCS : 1 BMS : 1 grid meter for this assignment
- Assumption: the battery is behind the grid meter, so grid load = site load + battery power. Not stated in the assignment; inferred from the peakshave example ("the grid connection stays at 100 kW")

Requirement per component:

- Power Conversion System (PCS)
  - Accepts a setpoint in kW
    - Positive setpoint charges the battery
    - Negative setpoint discharges the battery
  - Reports its current setpoint in kW
  - Assumption: the PCS reaches its setpoint immediately (no ramp rate)
- Battery Management System (BMS)
  - Reports State of Charge (SoC) in percent
    - Minimum is 0, maximum is 100
- Grid meter
  - Reports grid load in kW
    - Import (usage) from the grid is positive
    - Export to the grid is negative
- Energy Management System (EMS)
  - Sends a setpoint to the PCS at least once per second
  - Each cycle the EMS reads grid load (grid meter), SoC (BMS) and current setpoint (PCS)
  - Calculates site load without battery: site load = grid load - current setpoint
  - Has a configurable max import limit in kW (example: 100 kW)
  - Peakshaving: when site load is above the import limit, discharge by the excess
    - setpoint = -(site load - import limit)
  - Assumption: charge only from surplus; when site load is negative (export), charge with the surplus
    - setpoint = -site load
  - When site load is between 0 and the import limit, the battery is idle (setpoint = 0)
  - SoC limits (clamp, don't skip the cycle):
    - SoC at 0%: setpoint is never negative (no discharging)
    - SoC at 100%: setpoint is never positive (no charging)
  - Setpoint is clamped to the max PCS power
  - Decision: when the grid meter, BMS or PCS can't be read, it could and log an alarm (out of scope for this assignment)

Simulation requirements:

- One simulator process with one site model, exposing PCS, BMS and grid meter as separate HTTP interfaces
  - The EMS only knows the three interfaces, not the site model
- Site model
  - Grid load = site load + battery power (PCS setpoint)
  - SoC changes with charging and discharging over time (bonus)
    - SoC is limited to 0–100%
  - Site load follows a load profile that includes:
    - a peak above the import limit (shows peakshaving)
    - a period of export, e.g. solar surplus (shows charging)
- Assumptions (values not given in the assignment)
  - Battery capacity: e.g. 100 kWh
  - Max PCS power: e.g. 100 kW charge/discharge
  - Start SoC: e.g. 50%

Design requirements

- Requirement: EMS must be deployable to 500+ edge devices and supported for at least 5 years
- Decision: clear and simple control plane with status reporting
- Decision: two processes, EMS and simulator, communicating over HTTP (REST)
  - Reason: clear interfaces and testable boundaries; in reality PCS/BMS/grid meter are separate devices
  - Future: gRPC for a shared interface definition, or the device's own protocol (e.g. Modbus) in production
- Decision: the EMS reads the current setpoint from the PCS (GET) instead of remembering the last one it sent

AI Prompt: Create mermaid diagram of architecture and relationships between components
Reply:
Here are two diagrams: the component structure, and one control cycle over time. The endpoint names (GET /grid-meter/load etc.) are suggestions; rename them to whatever you pick.

1. Architecture and relationships

flowchart LR
subgraph EMSP["EMS process (C# console app)"]
LOOP["Control loop<br/>at least once per second"]
CTRL["Peakshave controller<br/>site load = grid load - setpoint<br/>import limit, surplus charging<br/>SoC + max power clamp"]
CON["Console output<br/>setpoints sent to PCS"]
LOOP --> CTRL
CTRL --> CON
end

    subgraph SIMP["Simulator process"]
        GRIDAPI["Grid meter API"]
        BMSAPI["BMS API"]
        PCSAPI["PCS API"]

        subgraph SITE["Site model (physics, hidden from EMS)"]
            PROFILE["Load profile<br/>peaks + solar export"]
            POWER["Battery power<br/>= PCS setpoint"]
            ENERGY["Battery energy<br/>capacity kWh -> SoC %"]
            GRID["Grid load<br/>= site load + battery power"]
            PROFILE --> GRID
            POWER --> GRID
            POWER -->|"charge / discharge over time"| ENERGY
        end

        GRIDAPI -.->|read| GRID
        BMSAPI -.->|read| ENERGY
        PCSAPI -.->|"read / write"| POWER
    end

    LOOP -->|"HTTP GET /grid-meter/load"| GRIDAPI
    LOOP -->|"HTTP GET /bms/soc"| BMSAPI
    LOOP -->|"HTTP GET /pcs/setpoint"| PCSAPI
    CTRL -->|"HTTP PUT /pcs/setpoint"| PCSAPI

2. One control cycle

sequenceDiagram
autonumber
participant EMS as EMS
participant G as Grid meter API
participant B as BMS API
participant P as PCS API
participant S as Site model

    loop at least once per second
        EMS->>G: GET grid load
        G->>S: read grid load
        G-->>EMS: grid load (kW)
        EMS->>B: GET SoC
        B->>S: read SoC
        B-->>EMS: SoC (%)
        EMS->>P: GET current setpoint
        P-->>EMS: current setpoint (kW)

        alt all reads succeeded
            Note over EMS: site load = grid load - current setpoint<br/>above limit: discharge excess<br/>below 0: charge surplus<br/>otherwise: 0<br/>clamp to SoC and max PCS power
            EMS->>P: PUT new setpoint
            P->>S: set battery power
        else a read failed or timed out
            EMS->>P: PUT setpoint 0
            Note over EMS: log alarm
        end
        EMS->>EMS: print setpoint to console
    end

    Note over S: Between cycles the site model updates<br/>SoC from battery power and time<br/>grid load from load profile + battery power

What the diagrams show:

Diagram 1: the EMS is the only client. It talks to three separate HTTP interfaces and never sees the site model. The physical relationships (PCS power changes the SoC and the grid load) exist only inside the simulator.
Diagram 2: the read → calculate → write order, the formula that uses the feedback, and the setpoint-0 fallback when a read fails. Drop the alt branch if you decide failure handling is out of scope.
The architecture diagram should go in the README. GitHub renders Mermaid blocks natively, so you can paste these in as-is.

AI prompt: Please put them in separate files so they can be imported later into the readme and I can preview them now

Reply:
I put each diagram in its own file:

docs/diagrams/architecture.md holds the components and their relationships.
docs/diagrams/control-cycle.md holds the sequence of one control cycle.
Each file is a short heading plus one Mermaid code block. GitHub renders them as-is, and you can copy the block straight into the README.

Previewing in VS Code: the built-in Markdown preview (Ctrl+Shift+V) doesn't draw Mermaid diagrams, and you don't have a Mermaid extension installed. Install "Markdown Preview Mermaid Support" (bierner.markdown-mermaid) and the preview will show both diagrams.

I couldn't render them here because no Mermaid tooling is installed, so the preview will be their first real check. If one fails to draw, send me the error.

Using them in the README: plain Markdown has no include, so you have two options:

Link to the files, e.g. See [architecture](docs/diagrams/architecture.md). GitHub renders the diagram when someone clicks through.
Paste the Mermaid block into the README. The diagram then shows inline, but you have two copies to keep in sync.

AI prompt: Please keep them simple and high level. No need for alarm logging for example as stated before
Reply:
I simplified both diagrams to high level and removed the failure/alarm branch.

architecture.md has two boxes: the EMS, and the simulator with the grid meter, BMS and PCS sitting on top of one site model. There are three arrows from the EMS: get grid load, get SoC, and get/set setpoint.
control-cycle.md shows one loop of at least once per second: read the three values, calculate the peakshave setpoint, set it on the PCS, and show it on the console.
I left out the formulas, endpoint names and site-model internals. Those belong in the requirements and README, not the diagrams.

Now that we have our requirements, lets start creating our feature files

AI prompt: Can you create the feature files for me for every component?
Reply:
I wrote one feature file per component in features/, all based on the v3 requirements:

pcs.feature: a new PCS starts idle; it accepts positive, negative and zero setpoints; it reports its current setpoint; and a new setpoint replaces the old one.
bms.feature: the BMS reports the SoC; the SoC goes up when charging and down when discharging (the bonus requirement); and it stays between 0% and 100%. It uses a 100 kWh battery, so 60 kW for 60 seconds is exactly 1%.
grid-meter.feature: import is positive and export is negative; the grid reading is the site load plus the battery power, so the meter sees the battery working.
ems.feature: the main one, grouped with Gherkin Rule blocks:
Peakshaving: includes the case where the grid already reads 100 kW while the battery discharges 20 kW, and the setpoint has to stay at −20. That scenario catches the flip-flop bug.
Import limit: the limit is configurable.
Surplus charging: the battery charges when the site exports.
Idle band: setpoint 0 between no export and the import limit.
SoC limits: no charging at 100% and no discharging at 0%, while still allowing the opposite direction.
Max PCS power: the setpoint is clamped to the PCS power limit.
Rate and console: at least one setpoint per second, each shown on the console.
The example values are the ones from the requirements: 100 kW import limit, 100 kW max PCS power and 100 kWh capacity. The situation columns in the example tables are just labels for readers; no step uses them.

I haven't run these through a Gherkin parser yet; that check happens once the step bindings exist. There's no test project yet either. When you create the Reqnroll project, move these files into its Features/ folder, or point the .csproj at features/.

Requirement and design phase done. Now up to dev env setup and implementation in last hour

Thursday 10-12-2026 ~40min

AI prompt: Create me a nix dev env flake that activates with direnv .envrc. This should contain C# dotnet with reqnroll so we can implement and run the bdd test
Reply:
The dev environment is ready. Run direnv allow once in the project folder, and the shell will load automatically from then on.

I checked it with a throwaway project: a Reqnroll scenario built and passed with dotnet test inside the shell. I deleted that project afterwards.

Files:

flake.nix: a dev shell with the .NET 10 SDK (the current LTS, dotnet 10.0.404). It also sets DOTNET_ROOT so IDE tooling can find the SDK, and turns off .NET telemetry.
.envrc: just use flake. Your system already has nix-direnv, so the shell is cached and only rebuilds when the flake changes.
flake.lock: pins nixpkgs so everyone gets the same SDK version.
.gitignore: now ignores .direnv/ and result.
Reqnroll comes from NuGet, not Nix. It's a package reference in the test project. When you create the test project inside the shell, add it with:

dotnet new xunit -n Emsy.Specs
dotnet add Emsy.Specs package Reqnroll.xUnit

dotnet new xunit -n Emsy.Specs
dotnet add Emsy.Specs package Reqnroll.xUnit
The NuGet package currently resolves to version 3.3.4. Then move the files from features/ into that project. You don't need any extra tools; the step bindings are plain C#.

I staged flake.nix, .envrc, flake.lock and .gitignore, because a flake can only see files that git tracks. Nothing is committed yet.

AI prompt: Setup the the project structure, no need for real implementation yet
Reply:
The project structure is set up and builds inside the dev shell. dotnet test finds all 36 scenarios, and all of them fail because no step definitions exist yet. That's the expected red starting point for BDD.

Emsy.slnx
src/
Emsy.Contracts/ shared HTTP routes and DTOs (grid load, SoC, setpoint)
Emsy.Ems/ console app
Devices/ IGridMeter, IBms, IPcs + HTTP client versions
Control/ PeakshaveController (pure calculation), ControlLoop, EmsOptions
Emsy.Simulator/ web app, one site model behind three device APIs
Site/ SiteModel, LoadProfile, SimulatorOptions
tests/
Emsy.Specs/ Reqnroll + xUnit
Features/ your 4 feature files (moved from features/)
StepDefinitions/ one empty binding class per component
Choices worth knowing:

PeakshaveController is separate from ControlLoop. The controller is a pure function with no HTTP calls, so most of ems.feature can test it directly and quickly. Only the rate and console scenarios need the loop.
The EMS talks to IGridMeter, IBms and IPcs interfaces. The specs can plug in fakes or the real SiteModel, so tests don't need HTTP.
Emsy.Contracts stands in for the gRPC interface definition from your design notes: both processes use the same routes and DTOs.
Stubs throw NotImplementedException, and the simulator's endpoints return 501 Not Implemented. Nothing has real logic yet.
Default values match the requirements: 100 kW import limit, 100 kW max PCS power, 100 kWh capacity, 50% start SoC.
Build warnings: there are 11, all of the same kind (CS9113, "parameter is unread"). They come from constructor parameters the stubs don't use yet and will go away as you implement them.

Git:

I moved the feature files with git mv, so they show as renames.
.gitignore now also ignores the generated \*.feature.cs files.
The new projects are untracked and nothing is committed.

AI prompt: Please give me all the decisions you made setting up this project and explain why
Reply:
Here's every decision I made while setting up the dev environment and the project structure. (Mine) marks choices I made on my own judgement; (yours) marks ones that implement something you'd already decided in RAW.md. Worth checking the "Mine" ones, especially the ones under "Worth revisiting" at the end.

Dev environment (Nix)
.NET 10 SDK (mine). It's the current LTS, so it's supported for three years. That's the best fit for an assignment that talks about 5 years of support.
nixpkgs from nixos-unstable, pinned by flake.lock (mine). Unstable has the newest SDK, and the lock file keeps everyone on exactly the same version anyway.
The flake supports Linux and macOS, x86 and ARM (mine). It costs nothing, and a reviewer may be on a Mac.
DOTNET_ROOT is set (mine). Without it, dotnet tool, generated app executables and IDE extensions often can't find the SDK on Nix.
Telemetry and the welcome banner are turned off (mine). That avoids sending usage data and keeps the shell output quiet.
.envrc contains just use flake (yours). Your system already has nix-direnv, which caches the shell, so nothing more is needed.
Reqnroll comes from NuGet, not Nix (mine). It's a library the test project references, not a tool. NuGet is the normal way to get it, and it keeps the version in the .csproj.
I staged flake.nix, .envrc and flake.lock in git (mine). A flake can only see files git tracks, so the shell wouldn't build otherwise. I staged them but didn't commit.
.gitignore additions (mine): .direnv/ and result (Nix output), and \*.feature.cs (generated by Reqnroll on every build).
Solution structure
Two runnable apps: Emsy.Ems and Emsy.Simulator (yours). These are your HTTP-boundary decision and the single simulated "site" from the relationship check.
A shared Emsy.Contracts project with routes and DTOs (mine, based on your gRPC note). Both sides use the same definitions, so the client and server can't drift apart. It's the lightweight version of "gRPC for a shared interface definition".
One test project, Emsy.Specs, for all components (mine). There are 4 feature files and 36 scenarios; splitting them over several projects adds setup without any benefit at this size.
The feature files moved into tests/Emsy.Specs/Features (mine). Reqnroll only generates tests for feature files inside the test project. I used git mv so the history follows them.
One step-definition class per component (mine). It matches the feature files, so it's easy to find where a step is defined.
.slnx solution format (mine, by default). It's what .NET 10 creates; it's a simpler XML format than the old .sln.
No shared Directory.Build.props (mine). The project templates already set the same options everywhere. It's worth adding later if you want warnings treated as errors across all projects.
Testing framework
Reqnroll with xUnit (Reqnroll.xUnit) (mine). xUnit is the most common .NET test runner. I'd verified it works in the Nix shell before setting up the project.
xUnit v2, not v3 (mine, by default). The template gave v2, and Reqnroll's main xUnit package targets v2. It works, so I didn't spend time on v3.
Missing steps show as failures (Reqnroll's default, which I left alone). Reqnroll throws "pending", and xUnit reports that as failed. That gives an honest red-to-green list. You could change it so missing steps show as skipped instead.
EMS design
PeakshaveController is a pure function, separate from ControlLoop (mine). All the peakshave rules can be tested without HTTP, timers or fakes, so most of ems.feature runs instantly and deterministically. The loop only handles timing, input/output and the console.
Device interfaces (IGridMeter, IBms, IPcs) with HTTP versions behind them (mine, following your "clear interfaces" decision). The EMS depends only on interfaces, so tests can plug in fakes or the real site model, and the HTTP clients can be swapped later (gRPC, Modbus) without touching the control logic.
The interfaces are async and take a CancellationToken (mine). They make network calls in real use, and the loop has to be able to stop cleanly.
IPcs has a get for the current setpoint (yours). It implements your decision to read the current setpoint from the PCS.
ControlLoop writes to a TextWriter, not straight to Console (mine). The "every setpoint is shown on the console" scenario can then check the output; in the app it's simply Console.Out.
EmsOptions holds the import limit, max PCS power and cycle interval (mine). These are the configurable values from the requirements, with the requirement defaults (100 kW, 100 kW, 1 s). Putting the interval there lets the rate scenario run quickly.
RunCycleAsync is separate from RunAsync (mine). Scenarios can run exactly one cycle ("When the EMS runs a control cycle") without waiting on a timer.
The EMS console app has no dependency-injection host (mine, for now). Its wiring is small, and a host adds setup you don't need within 3 hours.
Simulator design
Minimal API (the web template), not controllers (mine). It needs four endpoints, and a minimal API keeps them in a few lines.
One SiteModel behind all three device APIs (yours). It implements the site-model decision from the relationship check. The grid = site load + battery formula and the battery-behind-the-meter assumption are noted in its comments.
SiteModel.Advance(TimeSpan) moves time forward explicitly; there's no real clock (mine). The BMS scenarios ("60 kW for 60 seconds") run instantly and always give the same result. The simulator app will call it from a timer.
SiteLoadKw can be set directly (mine). The grid meter scenarios ("Given the site load is 120 kW") can then set the load without going through a load profile.
LoadProfile is a separate class (mine). The pattern of peaks and solar export is test-data-like content, and it stays out of the physics.
SimulatorOptions holds the capacity and start SoC (yours, with your default values). These are the values the assignment doesn't give, which you listed as assumptions.
API and stubs
Routes /grid-meter/load, /bms/soc and /pcs/setpoint; GET to read, PUT to set the setpoint (mine). There's one resource per device, and PUT fits because setting the same setpoint twice has the same effect.
Values are double in kW and %; DTOs are records (mine). double is simple and good enough for a simulation, and records are immutable data with value equality.
Stubs throw NotImplementedException; endpoints return 501 Not Implemented (mine). You asked for no real implementation, and this way nothing passes by accident.
I removed Class1.cs and UnitTest1.cs from the templates and kept appsettings.json and launchSettings.json (mine). The removed files were empty boilerplate. The kept ones will hold the simulator's configuration and port.
Things I deliberately left out
Behaviour when a read fails: you scoped it out.
A Nix package or deployment for the apps: that's your "could have".
Treating warnings as errors: the 11 current warnings are all unused parameters in the stubs.
A Docker or container setup.
Worth revisiting
Decision 18 (xUnit v2): worth revisiting only if you want the newest test runner.
Decision 16 (warnings as errors): with stricter settings shared across projects, code quality is more visible to the reviewers.
Decision 2 (nixos-unstable): pinning to a release branch would match the "5 years of support" story better.

Review of decision:

- Latest dotnet LTS SDK, good
- NixOS unstable, good for assingment, can use review IRL
- NixOS systems being broad, fine for assignment, can use review IRL
- DOTNET_ROOT set, good decision
- Emsy.Contracts, good decision to have declared and sharable interface dininition, gRPC like
- Emsy.Specs one test project, fine for assignment, do not like it for bigger IRL project, need to note this as desicion
- Using xUnit, good desicion, seems the default common test runner, v2 for now is fine, can use review IRL
- I like the interfaces design choice for testability and swapability
- Warnings as errors, I like, fail as fast as possible

Now that we have the test in place it is time to let AI create the implementation
AI prompt: Please create the implementation per component, adhere to BDD and run the test between implementation rounds and do not cheat
Reply:
All 36 scenarios pass, and the EMS and simulator work together over HTTP. I didn't change any feature file: every scenario passes as you wrote it.

How each round went
In every round I wrote the step definitions first, saw them fail, implemented the code, and then ran both that feature and the whole suite.

Round Before implementing After Full suite

1. PCS 5 failing (not implemented) 5/5 5/36
2. BMS 6 failing 6/6 11/36
3. Grid meter 6 failing 6/6 17/36
4. EMS 19 failing 19/19 36/36
5. HTTP wiring no scenarios cover it checked with a live run 36/36
   Checking the tests aren't cheating: I broke the controller on purpose in two ways, ran the tests, and then put the code back.

Ignoring the current setpoint made the 4 feedback scenarios fail.
Removing the SoC limits made the 2 SoC scenarios fail.
The tests catch exactly the mistakes they're meant to catch.

What was built
Simulator: separate classes for Pcs, Bms and GridMeter, joined in SiteModel. It's thread-safe, because the HTTP calls and the clock run at the same time.
LoadProfile is a one-minute cycle: normal use, a peak, a smaller peak, quiet, then solar export.
SiteClock moves the simulation forward.
The simulator listens on port 5080.
EMS: PeakshaveController does the calculation, and ControlLoop reads the three devices in parallel, sends the setpoint and prints it. There are HTTP clients for all three devices.
Tests: in-memory fake devices in Support/FakeDevices.cs, and each step-definition class is limited to its own feature, because both the BMS and EMS features use the step "the State of Charge is X%".
Not covered by any scenario
I added these during implementation. They fall outside your requirements or features, so I'm listing them:

Failed cycles are skipped, not fatal. If a cycle fails (for example because the simulator is down), the loop prints cycle failed: … and carries on; it doesn't crash. It doesn't send setpoint 0 and doesn't raise an alarm, in line with your scope decision.
HTTP timeout of 800 ms, so a device that hangs can't stall the 1-second loop.
TimeScale = 60 in the simulator: one real second counts as one minute of battery energy. Without it, the SoC would hardly move during a demo.
Three environment variables configure the EMS: EMSY_SIMULATOR_URL, EMSY_IMPORT_LIMIT_KW and EMSY_MAX_PCS_POWER_KW.
The HTTP layer has no automated tests. The endpoints, clients and both Program.cs files were only checked with the live run.
Known simplifications (worth a line in the README)
One-second lag after load changes. When the load changes, the grid shows the old battery power for one cycle (e.g. grid 85.0 just before the setpoint follows to −15). That's the normal lag of 1 Hz control.
A full or empty battery still "moves" power in the simulator. The SoC stays between 0 and 100%, but the grid meter would still show the power. The EMS's SoC rules prevent this from happening in practice.
No ramp rate and no conversion losses.
How to run it

dotnet run --project src/Emsy.Simulator # terminal 1
dotnet run --project src/Emsy.Ems # terminal 2
Nothing is committed.

Thursday 10-12-2026 ~20min

Now that there is an implementation in place that passes all test and runs. I'll use the remaining time ~20 minutes. To understand and go trough the implementation and change things were I feel the need. Also I'll use the time to create a good readme stating all decisions, achritecture and how to run the project.

Since C# is currenlt not my native language I let AI make most decisions here. I'm not very opininated about the language.

What I want to drive home from the way I did this exersise is that requirements are importent. This is the reason I spent 2/3 of the assiment time on getting the requirements and designs in place. When creating something in real life, these are the points were discusion needs to take place before implementation (not meaning they should not happen during implentation). This should make sure disucion is limited suring implementation and when there are any doubts you can refer back to the requirements and see why certain decisions have been made. Also, in this time where AI is doing more of our work then ever having clear requirements help and help creating good tests.

BDD test do not replace unit test, you can decide on what level you want to implemnt them. For this size project I decided not to have low level unit test

Refelction on the assingment:
I like the way I worked with creating requirements. I think those are really important and creates a good base for discusion and architature design. Because of the time constraint I let AI take the wheel mostly for the implementation part, I did not like this that much. This creates a bigger review burden that can be quite taxing. If I would to it again I would like to split it more 50/50.

AI promt: Create a README for me that has a short summary in the begining of the assingment, requiremnts extracted of the assingment, desing made and explicitly talk about the decisions in the appoeach of this assingment. After wards explain how to run and test and the program itself. Get this information from RAW.md
Reply:
Written for: the iwell reviewers reading your assignment.

I wrote README.md in your voice (first person), from RAW.md, and checked the values it quotes against the code. It's in this order:

Summary of the assignment, including the 120 kW peakshave example.
Approach and process: your time log (about 3 hours in total), your MoSCoW plan, and how you used AI.
Requirements: your final v3 version, with the assumptions labelled.
Design: both Mermaid diagrams, plus the project structure.
Decisions: process, architecture and tooling, each with its reason, then the trade-offs.
Running the program, with real example output from the live run and the configuration options.
Testing: all tests, one feature, or one scenario.
Reflection: your closing note on requirements vs. letting AI do the implementation.
Things you should know before sending it:

The infrastructure and life-cycle section is missing, and the assignment requires it. It covers software updates, OS patching, observability, security and 5 years of support. Your MoSCoW list marks it done, but RAW.md has no actual thoughts on it, so I didn't write them for you. Write it yourself, or ask me for a draft based on your Nix angle that you can then edit.
Battery capacity is 100 kWh in the README, not 200 kWh. Your v3 requirements say "e.g. 200 kWh", but the code and the feature files use 100, so the README follows the code. Update RAW.md if you care about the difference.
"Warnings as errors" isn't in the README. You liked the idea in your review of my setup decisions, but it was never set up in the project. Either set it up or leave it out, as I did.
The "BDD test report" should-have is still unchecked, so the README doesn't claim it.
Failure behaviour is described as it actually works. Your requirements call it out of scope, while the code prints cycle failed and keeps going. The README says both.
Nothing is committed.

I missed the The infrastructure and life-cycle section is missing

For the infrastructure I would heavely rely on nix and NixOS anywhere. Nix is declaretive and repoduceble, and can be rolled out remotely, proving a update mechanism. I would setup a grafana dashboard that would have a dashboard that only signles when there is anomaly as a main page. I would setup Nebula as a VPN serivce and have the keymanagemt also done decraltively and using SOPS.

AI Prompt: I added a short bit on infrastucture and lifecycle Update the e.g 200kW. Add warnings as errros add no BBD reporrt deu to lack of time. Be clear that failure was out of scope but still has been implemented by AI
Reply:
I made all four changes:

Battery capacity: RAW.md now says "e.g. 100 kWh", which matches the code and the README.
Warnings as errors: turned on for every project through a new Directory.Build.props. I confirmed all 4 projects pick it up. The build has 0 warnings and all 36 tests still pass.
README, Tooling section: there's a new bullet for warnings as errors, and another saying the BDD test report was dropped for lack of time.
README, failure handling: the trade-off now says plainly that failure handling was out of scope by your decision, but the AI implemented a minimal version anyway. It describes what that version does (skip the cycle, print cycle failed, keep running, 800 ms timeout) and that no scenario covers it.
Your infrastructure text was in RAW.md, not the README, so I turned it into a new Infrastructure and life-cycle management section, placed before "Running the program". It maps your points onto the assignment's topics: Nix/NixOS with nixos-anywhere for updates and patching, the anomaly-only Grafana dashboard for observability, and Nebula + SOPS for security.

I fixed the typos and added three small details you didn't write:

The update mechanism covers both the EMS and the OS.
Nebula connects the devices to the back office.
The dashboard shows the few devices that need attention rather than all 500.
Check that those match what you meant.

Nothing is committed.

