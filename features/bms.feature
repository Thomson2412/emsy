Feature: Battery Management System (BMS)
  The BMS reports the State of Charge (SoC) of the battery in percent.
  0% is empty, 100% is full.

  In the simulation the SoC responds to charging and discharging.

  Background:
    Given a battery with a capacity of 100 kWh

  Scenario: The BMS reports the State of Charge
    Given the State of Charge is 50%
    Then the BMS reports a State of Charge of 50%

  Scenario Outline: The State of Charge responds to charging and discharging
    Given the State of Charge is <start soc>%
    When the PCS runs at <setpoint> kW for <seconds> seconds
    Then the BMS reports a State of Charge of <end soc>%

    Examples:
      | start soc | setpoint | seconds | end soc |
      | 50        | 60       | 60      | 51      |
      | 50        | -60      | 60      | 49      |
      | 50        | 0        | 60      | 50      |

  Scenario: The State of Charge never goes above 100%
    Given the State of Charge is 99%
    When the PCS runs at 60 kW for 120 seconds
    Then the BMS reports a State of Charge of 100%

  Scenario: The State of Charge never goes below 0%
    Given the State of Charge is 1%
    When the PCS runs at -60 kW for 120 seconds
    Then the BMS reports a State of Charge of 0%
