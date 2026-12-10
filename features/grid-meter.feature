Feature: Grid meter
  The grid meter reports the load at the grid connection in kW.
  Import (usage) from the grid is positive, export to the grid is negative.

  Assumption: the battery is behind the grid meter, so the grid load is the
  site load plus the battery power and the grid meter sees the effect of
  charging and discharging. Not stated in the assignment; inferred from the
  peakshave example ("the grid connection stays at 100 kW").

  Scenario Outline: The grid meter reports import and export
    Given the site load is <site load> kW
    And the PCS setpoint is 0 kW
    Then the grid meter reports <grid load> kW

    Examples:
      | site load | grid load | situation                  |
      | 120       | 120       | import from the grid       |
      | -30       | -30       | export, e.g. solar surplus |
      | 0         | 0         | no import or export        |

  Scenario Outline: The grid meter sees the battery
    Given the site load is <site load> kW
    And the PCS setpoint is <setpoint> kW
    Then the grid meter reports <grid load> kW

    Examples:
      | site load | setpoint | grid load | situation                       |
      | 120       | -20      | 100       | discharging lowers the import   |
      | -30       | 30       | 0         | charging absorbs the export     |
      | 50        | 20       | 70        | charging adds to the import     |
