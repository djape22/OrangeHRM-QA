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
            Headless = true
        }
    );

var page =
    await browser.NewPageAsync();

var loginPage = new LoginPage(page);
var timePage = new TimePage(page);
var claimPage = new ClaimPage(page);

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

// Kreiramo ESS nalog povezan sa zaposlenom Anom.
await EnsureEssUserAsync();

// Na praznoj instalaciji prvo definišemo Timesheet period.
await EnsureTimesheetPeriodAsync();

// Kreiramo osnovne Time podatke.
await EnsureCustomerAsync();
await EnsureProjectAsync();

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

// Kreira kupca samo ako jos ne postoji.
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

// Kreira Claim Event samo ako jos ne postoji.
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

    // Nakon čuvanja očekujemo kompletnu Time navigaciju.
    await page
        .Locator(".oxd-topbar-body-nav-tab-item")
        .Filter(new() { HasText = "Project Info" })
        .WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
}
// Kreira zaposlenog samo ako Employee ID još ne postoji.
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