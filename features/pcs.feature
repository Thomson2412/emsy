Feature: Power Conversion System (PCS)
  The PCS charges and discharges the battery based on a setpoint in kW.
  A positive setpoint charges the battery, a negative setpoint discharges it.

  Assumption: the PCS reaches its setpoint immediately (no ramp rate).

  Scenario: A new PCS is idle
    Given a PCS
    Then the current setpoint is 0 kW

  Scenario Outline: The PCS accepts a setpoint
    Given a PCS
    When the setpoint is set to <setpoint> kW
    Then the current setpoint is <setpoint> kW
    And the battery is <state>

    Examples:
      | setpoint | state       |
      | 5        | charging    |
      | -5       | discharging |
      | 0        | idle        |

  Scenario: The latest setpoint replaces the previous one
    Given a PCS with a setpoint of 20 kW
    When the setpoint is set to -10 kW
    Then the current setpoint is -10 kW
