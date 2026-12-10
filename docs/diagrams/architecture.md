# Architecture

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
