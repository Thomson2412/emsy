# Control cycle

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
