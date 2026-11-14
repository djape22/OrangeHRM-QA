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

Start OrangeHRM:

```powershell
docker compose up -d