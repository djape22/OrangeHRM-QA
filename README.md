# OrangeHRM QA Automation Project

[![OrangeHRM QA CI](https://github.com/djape22/OrangeHRM-QA/actions/workflows/ci.yml/badge.svg)](https://github.com/djape22/OrangeHRM-QA/actions/workflows/ci.yml)

Diploma project: Design and automation of software testing using OrangeHRM.

## Project Objective

This project implements a complete QA process for the OrangeHRM open-source
application, including test planning, manual testing, UI and API automation,
test-data provisioning, regression testing, CI/CD execution and reporting.

## System Under Test

- Application: OrangeHRM OS
- Version: 5.9
- Local URL: `http://localhost:8080`
- CI URL: `http://localhost:8081`
- Database: MariaDB 10.11
- Test data: synthetic data only

## Test Coverage

The automated test suite covers:

- Authentication and session management
- Admin and user management
- PIM and employee management
- Leave management
- Time, timesheets and reports
- Recruitment
- My Info
- Performance
- Dashboard
- Directory
- Maintenance
- Claim
- Buzz
- OrangeHRM REST API

## Automation Stack

- C#
- .NET 10
- Microsoft Playwright
- NUnit
- Docker and Docker Compose
- Git and GitHub
- GitHub Actions

## Automated Test Data Provisioning

The provisioning project prepares repeatable test data before the test suite
runs. It creates or verifies:

- job title and employment status;
- organization unit;
- test employees and ESS user;
- employee job details and supervisor;
- customer, project and project activity;
- approved weekly timesheet with 40 hours;
- leave period, leave type and entitlements;
- claim event and expense type.

Provisioning is idempotent, meaning it can run repeatedly without creating
duplicate records.

## CI/CD Pipeline

GitHub Actions automatically:

1. restores and builds the .NET solution;
2. installs Playwright Chromium;
3. starts OrangeHRM and MariaDB containers;
4. installs a clean OrangeHRM instance;
5. provisions all required test data;
6. runs the complete automated test suite;
7. uploads the TRX test result as an artifact;
8. collects Docker logs when a failure occurs;
9. removes CI containers and volumes.

## Final Automated Test Result

- Total tests: **115**
- Passed: **115**
- Failed: **0**
- Skipped: **0**
- Result: **PASS**

The complete suite passes in a clean GitHub Actions environment.

## Project Structure

- `.github/workflows` – GitHub Actions CI pipeline
- `automation/OrangeHRM.Automation` – Playwright and NUnit tests
- `automation/OrangeHRM.Provisioning` – automated test-data provisioning
- `docs` – test plans, execution records and commands
- `evidence` – screenshots and test evidence
- `scripts` – OrangeHRM CI installation scripts
- `compose.yaml` – local Docker environment
- `compose.ci.yaml` – isolated CI environment

## Running Locally

Run all commands from the repository root.

### Prerequisites

- Docker Desktop is running.
- .NET 10 SDK is installed.
- Local configuration required by `TestSettings` is available.
- The local OrangeHRM installation is completed.
- Test accounts and credentials match the local configuration.

### Start OrangeHRM

```powershell
docker compose up -d
docker compose ps
```

Open http://localhost:8080 and verify that the login page is available.

Starting the containers does not complete the initial OrangeHRM
installation automatically.

### Restore and Build

```powershell
dotnet restore .\automation\OrangeHRM.Automation\OrangeHRM.Automation.slnx
dotnet build .\automation\OrangeHRM.Automation\OrangeHRM.Automation.slnx --configuration Release --no-restore
```

### Install Playwright Chromium

Run on first setup and after updating Playwright:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\automation\OrangeHRM.Automation\bin\Release\net10.0\playwright.ps1 install chromium
```

### Provision Test Data

Verify that the local configuration points to http://localhost:8080,
then run:

```powershell
dotnet run --project .\automation\OrangeHRM.Provisioning\OrangeHRM.Provisioning.csproj --configuration Release
```

Provisioning checks for existing records before creating the required
test data and updates selected employee settings when needed.

### Run All Automated Tests

After a successful Release build and provisioning:

```powershell
dotnet test .\automation\OrangeHRM.Automation\OrangeHRM.Automation.csproj --configuration Release --no-build --logger "trx;LogFileName=orangehrm-tests.trx" --results-directory .\TestResults
```

The TRX report is saved in `TestResults`.

If the source code changes, rebuild before using `--no-build`.

### Stop the Local Environment

Stop containers while preserving local database data:

```powershell
docker compose stop
```

## Test Data Dates

`TestCalendar` computes dates once from the UTC run date:

- full-day leave: a weekday at least seven days ahead (with `auto`);
- half-day leave: the next weekday after the full-day date;
- timesheet: the previous completed Monday–Sunday week;
- the temporary holiday: a Saturday in July of the current year.

`ORANGEHRM_TEST_LEAVE_DATE` may be omitted or set to `auto`. A valid future
weekday can still be supplied explicitly. An expired date or weekend in an
older `.env` falls back to the automatic date and is reported in the log.
Invalid date syntax produces a configuration error. Dates assume the prepared
Monday–Friday work week and January–December leave period.

Provisioning explicitly prepares entitlements for the current year and any
additional year used by the leave scenarios. My Leave filters include those
years. Time reports are restricted to the prepared week, so previously approved
weeks in a persistent database do not inflate the expected 40 hours.

Run provisioning before the suite, especially after a new week or year starts.
With an installed application, configured `.env` and Playwright already available,
this helper builds, prepares data and runs tests without editing `.env`:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\run-tests.ps1 -BaseUrl http://localhost:8080
```

Use `-BaseUrl http://localhost:8081` for the local CI instance. To prepare data
before Visual Studio **Run All Tests**, add `-PrepareOnly`; Visual Studio itself
uses its process environment or `.env` for the URL. The helper's URL override
lasts only for the helper invocation. `-Headed` displays the automated UI actions;
`-Filter "Name=TC_PIM_CREATE_001_CreateEmployee"` selects one test.

The helper and GitHub Actions pass a shared `ORANGEHRM_TEST_RUN_DATE` to both
processes so a midnight rollover between provisioning and tests cannot give
them different calendars. Direct Visual Studio runs use the current UTC date.

## Documentation and Evidence

- [Demonstration guide — Serbian](docs/demo-guide.md)
- [Project commands](docs/commands.md)
- [Test evidence index](evidence/README.md)
- [GitHub Actions executions](https://github.com/djape22/OrangeHRM-QA/actions)

The documented final execution contains 115 passed tests,
0 failed tests and 0 skipped tests.

This result applies to the covered scenarios and recorded execution.
It does not guarantee the absence of other application defects.

## CI Scope

The GitHub Actions workflow performs automated environment setup,
application installation, test-data provisioning and test execution.

It implements continuous integration and automated testing.
Production deployment is not included.