Feature: Energy Management System (EMS)
  The EMS reads the grid load, the State of Charge and the current PCS setpoint,
  and sends a peakshave setpoint to the PCS at least once per second.

  Assumption: the battery is behind the grid meter (see grid-meter.feature),
  so the grid load includes the battery power. Not stated in the assignment.

  The EMS works out the site load without the battery:
    site load = grid load - current setpoint
  and from that:
    - above the import limit: discharge the excess (peakshaving)
    - below 0 (export):       charge the surplus
    - otherwise:              idle (setpoint 0)
  The setpoint is clamped to the max PCS power and to the State of Charge.

  Background:
    Given the import limit is 100 kW
    And the max PCS power is 100 kW

  Rule: Peakshave when the import is above the import limit

    Scenario Outline: Discharge the import above the limit
      Given the grid load is <grid load> kW
      And the current setpoint is <current> kW
      And the State of Charge is 50%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is <new> kW

      Examples:
        | grid load | current | new | situation                            |
        | 120       | 0       | -20 | peak starts                          |
        | 100       | -20     | -20 | peak is shaved, setpoint stays       |
        | 90        | -20     | -10 | peak gets smaller                    |
        | 80        | -20     | 0   | peak is over                         |

    Scenario: The import limit is configurable
      Given the import limit is 50 kW
      And the grid load is 70 kW
      And the current setpoint is 0 kW
      And the State of Charge is 50%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is -20 kW

  Rule: Charge from surplus when exporting to the grid

    Scenario Outline: Charge the export
      Given the grid load is <grid load> kW
      And the current setpoint is <current> kW
      And the State of Charge is 50%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is <new> kW

      Examples:
        | grid load | current | new | situation                            |
        | -30       | 0       | 30  | export starts                        |
        | 0         | 30      | 30  | export is absorbed, setpoint stays   |
        | 10        | 30      | 20  | export gets smaller                  |

  Rule: Stay idle between no export and the import limit

    Scenario Outline: No peak and no export
      Given the grid load is <grid load> kW
      And the current setpoint is 0 kW
      And the State of Charge is 50%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is 0 kW

      Examples:
        | grid load |
        | 0         |
        | 50        |
        | 100       |

  Rule: The setpoint respects the State of Charge

    Scenario: Do not discharge an empty battery
      Given the grid load is 120 kW
      And the current setpoint is 0 kW
      And the State of Charge is 0%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is 0 kW

    Scenario: Do not charge a full battery
      Given the grid load is -30 kW
      And the current setpoint is 0 kW
      And the State of Charge is 100%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is 0 kW

    Scenario: An empty battery can still charge
      Given the grid load is -30 kW
      And the current setpoint is 0 kW
      And the State of Charge is 0%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is 30 kW

    Scenario: A full battery can still discharge
      Given the grid load is 120 kW
      And the current setpoint is 0 kW
      And the State of Charge is 100%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is -20 kW

  Rule: The setpoint respects the max PCS power

    Scenario Outline: Clamp to the max PCS power
      Given the grid load is <grid load> kW
      And the current setpoint is 0 kW
      And the State of Charge is 50%
      When the EMS runs a control cycle
      Then the setpoint sent to the PCS is <new> kW

      Examples:
        | grid load | new  |
        | 250       | -100 |
        | -150      | 100  |

  Rule: The EMS sends a setpoint at least once per second

    Scenario: Setpoints are sent continuously
      When the EMS runs for 5 seconds
      Then at least 5 setpoints are sent to the PCS

    Scenario: Every setpoint is shown on the console
      Given the grid load is 120 kW
      And the current setpoint is 0 kW
      And the State of Charge is 50%
      When the EMS runs a control cycle
      Then the console shows a setpoint of -20 kW
