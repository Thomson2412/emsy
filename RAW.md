Monday 07-12-2016 ~ 5min

First start with a brain dump in somewhat MoSCoW

- Must have
  - [ ] Good documentation of thought process (every step)
    - [ ] Requirements extracted from assignment
  - [ ] BDD feature files of all (functional) requirements
  - [ ] BDD Implemented in C#
  - [ ] Diagram of proposed architecture (Before implementation)
    - [ ] Dev env with nix
- Should have
  - [ ] BDD test report
  - [ ] Quick setup, build and deploy off application, with nix
- Could have
  - [ ] Deployment on 500 "devices" with nix ofc ;)

Found https://reqnroll.net/ as BDD framework for C#

tueseday 07-12-2016 ~25 min

Create repo on github

Go trough assignment again, read carefully and try to extract requirements and compose the feature files

Requirement per Energy Management System (EMS) component:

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
