using Microsoft.Playwright;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

/*Ovaj prvi deo provisioning-a radi sledeće:
- prijavljuje administratora;
- proverava da li podatak postoji;
- postojeći podatak preskače;
- nepostojeći podatak kreira;
- čeka potvrdu Successfully Saved;
- ispisuje šta je uradio.*/

Console.WriteLine("Starting OrangeHRM test data provisioning...");

using var playwright =
    await Playwright.CreateAsync();

await using var browser =
    await playwright.Chromium.LaunchAsync(
        new()
        {
            Headless = true,
            SlowMo = 0
        }
    );

var page =
    await browser.NewPageAsync();

var loginPage = new LoginPage(page);
var timePage = new TimePage(page);
var claimPage = new ClaimPage(page);
var leavePage = new LeavePage(page);

var pimPage = new PimPage(page);
var adminPage = new AdminPage(page);

// Prijavljujemo administratora.
await page.GotoAsync(TestSettings.BaseUrl);

await loginPage.LoginAsync(
    TestSettings.AdminUsername,
    TestSettings.AdminPassword
);

// Kreiramo osnovne Job konfiguracione podatke.
await EnsureJobTitleAsync();
await EnsureEmploymentStatusAsync();

await EnsureOrganizationUnitAsync();

// Kreiramo stalne zaposlene potrebne testovima.
await EnsureEmployeeAsync(
    "QA",
    "Automation",
    "Employee",
    TestSettings.TestEmployeeId
);

await EnsureEmployeeAsync(
    "Ana",
    "Marija",
    "Tester",
    "QA-ESS-002"
);

// Dodeljujemo radne podatke stalnom testnom zaposlenom.
await EnsureEmployeeJobDetailsAsync();

await EnsureEmployeeSupervisorAsync();

// Kreiramo ESS nalog povezan sa zaposlenom Anom.
await EnsureEssUserAsync();

// Na praznoj instalaciji prvo definišemo Timesheet period.
await EnsureTimesheetPeriodAsync();

// Kreiramo osnovne Time podatke.
await EnsureCustomerAsync();
await EnsureProjectAsync();

await EnsureProjectActivityAsync();

await EnsureApprovedTimesheetAsync();

await EnsureLeavePeriodAsync();

// Kreiramo osnovne Leave podatke.
await EnsureLeaveTypeAsync();

// Tekuća godina pokriva postojeće provere, a naredna prelazak godine.
foreach (var year in TestSettings.Calendar.EntitlementYears)
{
    await EnsureLeaveEntitlementAsync(TestSettings.TestEmployeeName, year);
    await EnsureLeaveEntitlementAsync(TestSettings.EssEmployeeName, year);
}

// Otvaramo Claim modul pre korišćenja Configuration menija.
await claimPage.OpenAsync();

// Kreiramo osnovne Claim podatke.
await EnsureClaimEventAsync();
await EnsureExpenseTypeAsync();
Console.WriteLine(
    "Base Time and Claim data provisioning completed successfully."
);

// Čeka da se traženi zapis pojavi.
// Ako se ne pojavi u roku, smatramo da ne postoji.
async Task<bool> RecordExistsAsync(ILocator locator)
{
    try
    {
        await locator.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        return true;
    }
    catch (TimeoutException)
    {
        return false;
    }
}

// Kreira Job Title samo ako još ne postoji.
async Task EnsureJobTitleAsync()
{
    await adminPage.OpenJobTitlesAsync();

    if (await RecordExistsAsync(
            adminPage.JobTitleRow(
                TestSettings.TestJobTitle
            )
        ))
    {
        Console.WriteLine(
            $"Job title already exists: {TestSettings.TestJobTitle}"
        );

        return;
    }

    await adminPage.CreateJobTitleAsync(
        TestSettings.TestJobTitle
    );

    await adminPage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created job title: {TestSettings.TestJobTitle}"
    );
}

// Kreira Employment Status samo ako još ne postoji.
async Task EnsureEmploymentStatusAsync()
{
    await adminPage.OpenEmploymentStatusesAsync();

    if (await RecordExistsAsync(
            adminPage.EmploymentStatusRow(
                TestSettings.TestEmploymentStatus
            )
        ))
    {
        Console.WriteLine(
            $"Employment status already exists: " +
            $"{TestSettings.TestEmploymentStatus}"
        );

        return;
    }

    await adminPage.CreateEmploymentStatusAsync(
        TestSettings.TestEmploymentStatus
    );

    await adminPage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created employment status: " +
        $"{TestSettings.TestEmploymentStatus}"
    );
}

// Kreira QA Department samo ako jos ne postoji.
async Task EnsureOrganizationUnitAsync()
{
    await adminPage.OpenOrganizationStructureAsync();

    if (await RecordExistsAsync(
            adminPage.OrganizationUnit(
                TestSettings.TestSubUnit
            )
        ))
    {
        Console.WriteLine(
            $"Organization unit already exists: " +
            $"{TestSettings.TestSubUnit}"
        );

        return;
    }

    await adminPage.CreateOrganizationUnitAsync(
        "QA",
        TestSettings.TestSubUnit,
        "Department for automated QA testing."
    );

    Console.WriteLine(
        $"Created organization unit: {TestSettings.TestSubUnit}"
    );
}

// Kreira kupca samo ako jos ne postoji.
async Task EnsureCustomerAsync()
{
    await timePage.OpenCustomersAsync();

    if (await RecordExistsAsync(
            timePage.CustomerRow(
                TestSettings.TestCustomerName
            )
        ))
    {
        Console.WriteLine(
            $"Customer already exists: " +
            $"{TestSettings.TestCustomerName}"
        );

        return;
    }

    await timePage.OpenAddCustomerFormAsync();

    await timePage.CreateCustomerAsync(
        TestSettings.TestCustomerName,
        "Permanent customer for automated QA tests."
    );

    await timePage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created customer: {TestSettings.TestCustomerName}"
    );
}

// Kreira projekat samo ako jos ne postoji.
async Task EnsureProjectAsync()
{
    await timePage.OpenProjectsAsync();

    if (await RecordExistsAsync(
         timePage.ProjectRow(
             TestSettings.TestProjectName
         )
     ))
    {
        Console.WriteLine(
            $"Project already exists: " +
            $"{TestSettings.TestProjectName}"
        );

        return;
    }

    await timePage.OpenAddProjectFormAsync();

    await timePage.CreateProjectAsync(
        TestSettings.TestProjectName,
        TestSettings.TestCustomerName,
        "Permanent project for automated QA tests."
    );

    await timePage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created project: {TestSettings.TestProjectName}"
    );
}

// Kreira aktivnost unutar projekta samo ako jos ne postoji.
async Task EnsureProjectActivityAsync()
{
    await timePage.OpenProjectDetailsAsync(
        TestSettings.TestProjectName
    );

    if (await RecordExistsAsync(
            timePage.ProjectActivityRow(
                TestSettings.TestProjectActivity
            )
        ))
    {
        Console.WriteLine(
            $"Project activity already exists: " +
            $"{TestSettings.TestProjectActivity}"
        );

        return;
    }

    await timePage.CreateProjectActivityAsync(
        TestSettings.TestProjectName,
        TestSettings.TestProjectActivity
    );

    Console.WriteLine(
        $"Created project activity: " +
        $"{TestSettings.TestProjectActivity}"
    );
}

// Kreira i odobrava stalni timesheet potreban Time izveštajima.
async Task EnsureApprovedTimesheetAsync()
{
    var expectedPeriod = TestSettings.Calendar.TimesheetPeriod;

    await timePage.OpenEmployeeTimesheetAsync(
        TestSettings.TestEmployeeName
    );

    await timePage.OpenTimesheetPeriodAsync(
        expectedPeriod
    );

    // Čekamo da se učita sadržaj izabranog perioda.
    await timePage.TimesheetStatus("Approved")
        .Or(timePage.EditTimesheetButton)
        .Or(timePage.CreateTimesheetButton)
        .First
        .WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 30000
            }
        );

    // Ne pravimo duplikat ako je timesheet već odobren.
    if (await timePage.TimesheetStatus("Approved")
            .IsVisibleAsync())
    {
        Console.WriteLine(
            $"Approved timesheet already exists: {expectedPeriod}"
        );

        return;
    }

    await timePage.CreateWeeklyTimesheetAsync(
        TestSettings.TestProjectName,
        TestSettings.TestProjectActivity
    );

    await timePage.SubmitAndApproveTimesheetAsync();

    Console.WriteLine(
        $"Created approved timesheet: {expectedPeriod} - 40 hours"
    );
}

// Na praznoj instalaciji definiše godišnji Leave period.
// Na praznoj instalaciji definiše godišnji Leave period.
async Task EnsureLeavePeriodAsync()
{
    await leavePage.LeaveMenu.ClickAsync();

    var leavePeriodHeading =
        page.GetByText(
            "Leave Period",
            new() { Exact = true }
        );

    // Čekamo ili početnu Leave Period formu
    // ili kompletnu Leave navigaciju.
    await leavePeriodHeading
        .Or(leavePage.ConfigureMenu)
        .First
        .WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 30000
            }
        );

    if (await leavePeriodHeading.IsVisibleAsync())
    {
        // Podrazumevani period je January 01 - December 31.
        await page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        ).ClickAsync();

        Console.WriteLine(
            "Leave period configured: January 01 - December 31."
        );
    }
    else
    {
        Console.WriteLine(
            "Leave period is already configured."
        );
    }

    // Posle čuvanja čekamo kompletnu Leave navigaciju.
    await leavePage.ConfigureMenu.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30000
        }
    );
}
// Kreira Leave Type samo ako jos ne postoji.
async Task EnsureLeaveTypeAsync()
{
    await leavePage.OpenLeaveTypesAsync();

    if (await RecordExistsAsync(
            leavePage.LeaveTypeRow(
                TestSettings.TestLeaveType
            )
        ))
    {
        Console.WriteLine(
            $"Leave type already exists: " +
            $"{TestSettings.TestLeaveType}"
        );

        return;
    }

    await leavePage.OpenAddLeaveTypeFormAsync();

    await leavePage.CreateLeaveTypeAsync(
        TestSettings.TestLeaveType
    );

    await leavePage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created leave type: {TestSettings.TestLeaveType}"
    );
}

// Dodeljuje dane odsustva samo ako entitlement jos ne postoji.
async Task EnsureLeaveEntitlementAsync(string employeeName, int year)
{
    await leavePage.OpenEmployeeEntitlementsAsync();

    await leavePage.SearchEmployeeEntitlementsAsync(
        employeeName,
        TestSettings.TestLeaveType,
        year
    );

    if (await RecordExistsAsync(
            leavePage.EntitlementRow(
                TestSettings.TestLeaveType
            )
        ))
    {
        Console.WriteLine(
            $"Leave entitlement already exists: {employeeName} - {year}"
        );

        return;
    }

    await leavePage.OpenAddEntitlementsAsync();

    await leavePage.CreateEntitlementAsync(
        employeeName,
        TestSettings.TestLeaveType,
        TestSettings.TestLeaveEntitlementDays,
        year
    );

    // Proveravamo stvarno stanje umesto kratkotrajne toast poruke.
    await leavePage.OpenEmployeeEntitlementsAsync();

    await leavePage.SearchEmployeeEntitlementsAsync(
        employeeName,
        TestSettings.TestLeaveType,
        year
    );

    await leavePage.TotalEntitlement(
        TestSettings.TestLeaveEntitlementDays
    ).WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created leave entitlement: {employeeName} - " +
        $"{TestSettings.TestLeaveEntitlementDays} days"
    );
}

// Kreira Claim Event samo ako jos ne postoji.
async Task EnsureClaimEventAsync()
{
    const string eventName =
        "QA Claim Request Event";

    await claimPage.OpenEventsAsync();

    if (await RecordExistsAsync(
            claimPage.EventRow(eventName)
        ))
    {
        Console.WriteLine(
            $"Claim event already exists: {eventName}"
        );

        return;
    }

    await claimPage.OpenAddEventFormAsync();

    await claimPage.CreateEventAsync(
        eventName,
        "Permanent event for automated QA tests.",
        true
    );

    await claimPage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created claim event: {eventName}"
    );
}

// Kreira Expense Type samo ako jos ne postoji.
async Task EnsureExpenseTypeAsync()
{
    const string expenseTypeName =
        "QA Claim Expense Type";

    await claimPage.OpenExpenseTypesAsync();

    if (await RecordExistsAsync(
         claimPage.ExpenseTypeRow(expenseTypeName)
     ))
    {
        Console.WriteLine(
            $"Expense type already exists: {expenseTypeName}"
        );

        return;
    }

    await claimPage.OpenAddExpenseTypeFormAsync();

    await claimPage.CreateExpenseTypeAsync(
        expenseTypeName,
        "Permanent expense type for automated QA tests.",
        true
    );

    await claimPage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
    $"Created expense type: {expenseTypeName}"
);
}

// Na prvoj poseti Time modulu OrangeHRM zahteva
// definisanje prvog dana radne nedelje.
async Task EnsureTimesheetPeriodAsync()
{
    await timePage.OpenAsync();

    var defineTimesheetPeriodHeading =
        page.GetByText(
            "Define Timesheet Period",
            new() { Exact = true }
        );

    var projectInfoMenu =
        page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Project Info" });

    // Čekamo ili početnu formu ili kompletnu Time navigaciju.
    await defineTimesheetPeriodHeading
        .Or(projectInfoMenu)
        .First
        .WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 30000
            }
        );

    if (await defineTimesheetPeriodHeading.IsVisibleAsync())
    {
        // Monday je već podrazumevano izabran.
        await page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        ).ClickAsync();

        Console.WriteLine(
            "Timesheet period configured: Monday."
        );
    }
    else
    {
        Console.WriteLine(
            "Timesheet period is already configured."
        );
    }

    // Posle čuvanja čekamo kompletnu Time navigaciju.
    await projectInfoMenu.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30000
        }
    );
}// Kreira zaposlenog samo ako Employee ID još ne postoji.
async Task EnsureEmployeeAsync(
    string firstName,
    string middleName,
    string lastName,
    string employeeId)
{
    await pimPage.OpenAsync();
    await pimPage.SearchByEmployeeIdAsync(employeeId);

    var employeeRow =
     pimPage.EmployeeRowById(employeeId);

    try
    {
        // Čekamo da OrangeHRM završi pretragu i prikaže red.
        await employeeRow.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        Console.WriteLine(
            $"Employee already exists: {employeeId}"
        );

        return;
    }
    catch (TimeoutException)
    {
        // Red se nije pojavio, pa zaposleni još ne postoji.
    }

    await pimPage.OpenAddEmployeeFormAsync();

    await pimPage.CreateEmployeeAsync(
        firstName,
        middleName,
        lastName,
        employeeId
    );

    await pimPage.PersonalDetailsHeading.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created employee: {firstName} {middleName} " +
        $"{lastName} ({employeeId})"
    );
}

// Dodeljuje Job Title, Employment Status i Sub Unit testnom zaposlenom.
async Task EnsureEmployeeJobDetailsAsync()
{
    await pimPage.OpenAsync();

    await pimPage.SearchByEmployeeIdAsync(
        TestSettings.TestEmployeeId
    );

    var employeeRow =
        pimPage.EmployeeRowById(TestSettings.TestEmployeeId);

    await employeeRow.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    await pimPage.OpenEmployeeDetailsByIdAsync(
        TestSettings.TestEmployeeId
    );

    await pimPage.OpenJobDetailsAsync();

    var currentJobTitle =
        (await pimPage.EmployeeJobTitleDropdown.InnerTextAsync())
        .Trim();

    var currentEmploymentStatus =
        (await pimPage.EmployeeEmploymentStatusDropdown.InnerTextAsync())
        .Trim();

    var currentSubUnit =
        (await pimPage.EmployeeSubUnitDropdown.InnerTextAsync())
        .Trim();

    if (currentJobTitle == TestSettings.TestJobTitle &&
        currentEmploymentStatus ==
            TestSettings.TestEmploymentStatus &&
        currentSubUnit == TestSettings.TestSubUnit)
    {
        Console.WriteLine(
            $"Employee job details already configured: " +
            $"{TestSettings.TestEmployeeId}"
        );

        return;
    }

    await pimPage.UpdateJobDetailsAsync(
        TestSettings.TestJobTitle,
        TestSettings.TestEmploymentStatus,
        TestSettings.TestSubUnit
    );

    Console.WriteLine(
        $"Configured employee job details: " +
        $"{TestSettings.TestEmployeeId}"
    );
}

// Dodeljuje supervizora stalnom testnom zaposlenom.
async Task EnsureEmployeeSupervisorAsync()
{
    await pimPage.OpenAsync();

    await pimPage.SearchByEmployeeIdAsync(
        TestSettings.TestEmployeeId
    );

    var employeeRow =
        pimPage.EmployeeRowById(TestSettings.TestEmployeeId);

    await employeeRow.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    await pimPage.OpenEmployeeDetailsByIdAsync(
        TestSettings.TestEmployeeId
    );

    await pimPage.OpenReportToAsync();

    if (await RecordExistsAsync(
            pimPage.SupervisorRow(
                TestSettings.TestSupervisorName
            )
        ))
    {
        Console.WriteLine(
            $"Employee supervisor already configured: " +
            $"{TestSettings.TestSupervisorName}"
        );

        return;
    }

    await pimPage.AddSupervisorAsync(
        TestSettings.TestSupervisorName,
        "Direct"
    );

    Console.WriteLine(
        $"Configured employee supervisor: " +
        $"{TestSettings.TestSupervisorName}"
    );
}

// Kreira ESS nalog samo ako username još ne postoji.
async Task EnsureEssUserAsync()
{
    await adminPage.OpenAsync();
    await adminPage.SearchByUsernameAsync(
        TestSettings.EssUsername
    );
    //Koristimo cekanje da se tabela ucitava
    if (await RecordExistsAsync(
         adminPage.UserRow(
             TestSettings.EssUsername
         )
     ))
    {
        Console.WriteLine(
            $"ESS user already exists: {TestSettings.EssUsername}"
        );

        return;
    }

    await adminPage.OpenAddUserFormAsync();
    await adminPage.SelectUserRoleAsync("ESS");
    await adminPage.SelectEmployeeAsync(
        TestSettings.EssEmployeeName
    );
    await adminPage.SelectStatusAsync("Enabled");
    await adminPage.FillUsernameAsync(
        TestSettings.EssUsername
    );
    await adminPage.FillPasswordsAsync(
        TestSettings.EssPassword
    );
    await adminPage.SaveUserAsync();

    await adminPage.SuccessfullySavedMessage.WaitForAsync(
        new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        }
    );

    Console.WriteLine(
        $"Created ESS user: {TestSettings.EssUsername}"
    );
}