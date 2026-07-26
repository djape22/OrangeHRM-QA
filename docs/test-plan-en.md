# OrangeHRM Test Plan

**Project:** OrangeHRM QA Project  
**Version:** 0.1  
**Date:** 2026-07-26  
**Test Engineer:** Predrag Gacesa  

## 1. Objective

The objective is to evaluate the quality of OrangeHRM 5.9 through a complete risk-based QA process that includes manual testing, UI automation, selected API testing, defect reporting and regression testing.

## 2. Scope

### Detailed testing

- Authentication and session management
- Admin and user roles
- PIM employee management
- Leave management
- Time and attendance
- Recruitment
- My Info and employee privacy

### Selected scenarios

- Performance
- Claim
- Maintenance

### Smoke and regression coverage

- Dashboard
- Directory
- Buzz

## 3. Out of Scope

- Payroll and bonus calculation, because they are not included as complete functional modules in OrangeHRM Starter 5.9
- OrangeHRM mobile application
- Full penetration testing
- High-load and stress testing
- Paid OrangeHRM modules
- Real employee or company data

## 4. Test Approach

Testing will use:

- Risk-based testing
- Black-box testing
- Exploratory testing
- Positive and negative scenarios
- Equivalence partitioning
- Boundary-value analysis
- Decision tables
- State-transition testing
- Role-based access control testing
- End-to-end business scenarios
- Smoke and regression testing

## 5. Test Types

- Functional testing
- UI testing
- API testing of selected available endpoints
- Integration testing between related modules
- Data validation testing
- Authentication and authorization testing
- Basic usability and accessibility checks
- Browser compatibility testing
- Regression testing

## 6. Test Environment

- OrangeHRM Starter 5.9
- MariaDB 10.11
- Docker Desktop and Docker Compose
- Windows 11
- Microsoft Edge and Google Chrome
- Local URL: http://localhost:8080
- Synthetic test data only

## 7. Automation

Automation will be implemented using:

- C#
- .NET
- Playwright for .NET
- NUnit
- Page Object Model
- Data-driven tests
- GitHub Actions

Critical smoke and regression scenarios will be prioritized for automation.

## 8. Entry Criteria

Testing can begin when:

- The local environment is available
- Application and database containers are healthy
- Administrator login works
- Initial database backup and encryption key backup exist
- Test scope and risks are documented

## 9. Exit Criteria

Testing is complete when:

- All critical and high-priority test cases are executed
- No unresolved critical defects remain
- High-severity defects are resolved or formally accepted
- Automated smoke and regression tests pass
- Test results and defects are documented
- The final quality report is prepared

## 10. Deliverables

- Test Plan
- Feature and risk inventory
- Test scenarios and test cases
- Test data
- Requirements Traceability Matrix
- Defect reports with evidence
- C# automated test project
- Automated execution reports
- GitHub Actions workflow
- Final test report
- Diploma documentation and defense presentation

## 11. Metrics

- Number of planned and executed test cases
- Passed, failed and blocked test cases
- Requirements and module coverage
- Defects by severity and module
- Defect detection and resolution status
- Automated test coverage
- Regression pass rate

## 12. Schedule

- Weeks 1–2: environment, scope, requirements and risks
- Weeks 3–5: manual functional and exploratory testing
- Weeks 6–9: C# UI automation
- Week 10: selected API, authorization and compatibility testing
- Week 11: regression testing and defect retesting
- Week 12: final report, thesis documentation and defense preparation

## 13. Main Risks

- Excessive scope for one tester
- Destructive Maintenance operations
- Test-data dependencies between modules
- Changes in application state affecting repeatability
- Unavailable or undocumented API endpoints
- Accidental exposure of credentials or HR data

Destructive tests will only be executed locally after creating a recoverable database backup.