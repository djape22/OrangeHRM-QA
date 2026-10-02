using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;
using Microsoft.Playwright;

namespace OrangeHRM.Automation;
/*prijavljuje administratora;
otvara PIM modul;
proverava naslov Employee Information.*/
[TestFixture]
public class PimTests : PageTest
{
    private async Task<PimPage> LoginAndOpenPimAsync()
    {
        var loginPage = new LoginPage(Page);
        var pimPage = new PimPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await pimPage.OpenAsync();

        return pimPage;
    }

    private async Task CleanupEmployeeAsync(
    PimPage pimPage,
    string employeeId)
    {
        await pimPage.OpenAsync();
        await pimPage.SearchByEmployeeIdAsync(employeeId);

        var employeeRow = pimPage.EmployeeRowById(employeeId);

        try
        {
            await employeeRow.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });
        }
        catch (System.TimeoutException)
        {
            return;
        }

        await pimPage.DeleteEmployeeByIdAsync(employeeId);
    }

    [Test]
    public async Task TC_PIM_SMOKE_001_AdminCanOpenEmployeeList()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await Expect(pimPage.EmployeeInformationHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_PIM_READ_001_SearchEmployeeByName()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchByEmployeeNameAsync(
            TestSettings.TestEmployeeName
        );

        await Expect(
            pimPage.EmployeeRow(TestSettings.TestEmployeeName)
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_PIM_READ_002_SearchEmployeeById()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchByEmployeeIdAsync(
            TestSettings.TestEmployeeId
        );

        await Expect(
            pimPage.EmployeeRowById(TestSettings.TestEmployeeId)
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_PIM_FILTER_001_ResetClearsEmployeeId()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchByEmployeeIdAsync(
            TestSettings.TestEmployeeId
        );

        await Expect(pimPage.EmployeeIdInput)
            .ToHaveValueAsync(TestSettings.TestEmployeeId);

        await pimPage.ResetFiltersAsync();

        await Expect(pimPage.EmployeeIdInput)
            .ToHaveValueAsync("");              //predstavlja prazan tekst, odnosno očekujemo da posle klika na Reset polje nema nikakvu vrednost.
    }

    [Test]
    public async Task TC_PIM_FILTER_002_SearchByEmploymentStatus()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchByEmploymentStatusAsync(
            TestSettings.TestEmploymentStatus
        );

        await Expect(
            pimPage.EmployeeRowById(TestSettings.TestEmployeeId)
        ).ToContainTextAsync(TestSettings.TestEmploymentStatus);
    }

      /*da opcija može da se izabere;
        da izabrana vrednost ostaje prikazana;
        da pretraga uključuje našeg trenutnog zaposlenog.*/
    [Test]
    public async Task TC_PIM_FILTER_003_IncludeCurrentAndPastEmployees()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchByIncludeAsync(
            "Current and Past Employees"
        );

        await Expect(pimPage.IncludeDropdown)
            .ToContainTextAsync("Current and Past Employees");

        await Expect(
            pimPage.EmployeeRowById(TestSettings.TestEmployeeId)
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_PIM_FILTER_004_SearchBySupervisorName()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchBySupervisorNameAsync(
            TestSettings.TestSupervisorName
        );

        var employeeRow = pimPage.EmployeeRowById(
            TestSettings.TestEmployeeId
        );

        await Expect(employeeRow)
            .ToBeVisibleAsync();

        await Expect(employeeRow)
            .ToContainTextAsync(TestSettings.TestSupervisorName);
    }

    [Test]
    public async Task TC_PIM_FILTER_005_SearchByJobTitle()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchByJobTitleAsync(
            TestSettings.TestJobTitle
        );

        var employeeRow = pimPage.EmployeeRowById(
            TestSettings.TestEmployeeId
        );

        await Expect(employeeRow)
            .ToBeVisibleAsync();

        await Expect(employeeRow)
            .ToContainTextAsync(TestSettings.TestJobTitle);
    }

    [Test]
    public async Task TC_PIM_FILTER_006_SearchBySubUnit()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchBySubUnitAsync(
            TestSettings.TestSubUnit
        );

        var employeeRow = pimPage.EmployeeRowById(
            TestSettings.TestEmployeeId
        );

        await Expect(employeeRow)
            .ToBeVisibleAsync();

        await Expect(employeeRow)
            .ToContainTextAsync(TestSettings.TestSubUnit);
    }

    [Test]
    public async Task TC_PIM_FILTER_007_SearchByStatusAndSubUnit()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.SearchByStatusAndSubUnitAsync(
            TestSettings.TestEmploymentStatus,
            TestSettings.TestSubUnit
        );

        var employeeRow = pimPage.EmployeeRowById(
            TestSettings.TestEmployeeId
        );

        await Expect(employeeRow)
            .ToBeVisibleAsync();

        await Expect(employeeRow)
            .ToContainTextAsync(TestSettings.TestEmploymentStatus);

        await Expect(employeeRow)
            .ToContainTextAsync(TestSettings.TestSubUnit);
    }

    [Test]
    public async Task TC_PIM_CREATE_001_CreateEmployee()
    {
        var pimPage = await LoginAndOpenPimAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var firstName = "PIM";
        var middleName = "QA";
        var lastName = $"Auto{uniqueCode}";
        var employeeId = $"Q{uniqueCode}";

        try
        {
            await pimPage.OpenAddEmployeeFormAsync();

            await Expect(pimPage.AddEmployeeHeading)
                .ToBeVisibleAsync();

            await pimPage.CreateEmployeeAsync(
                firstName,
                middleName,
                lastName,
                employeeId
            );

            await Expect(pimPage.PersonalDetailsHeading)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            await Expect(pimPage.EmployeeIdInput)
                .ToHaveValueAsync(employeeId);
        }
        finally
        {
            await CleanupEmployeeAsync(pimPage, employeeId);
        }
    }

    [Test]
    public async Task TC_PIM_UPDATE_001_UpdateEmployee()
    {
        var pimPage = await LoginAndOpenPimAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var firstName = "PIM";
        var middleName = "QA";
        var originalLastName = $"Auto{uniqueCode}";
        var updatedLastName = $"Updated{uniqueCode}";
        var employeeId = $"Q{uniqueCode}";

        try
        {
            // Kreiranje privremenog zaposlenog
            await pimPage.OpenAddEmployeeFormAsync();

            await pimPage.CreateEmployeeAsync(
                firstName,
                middleName,
                originalLastName,
                employeeId
            );

            await Expect(pimPage.PersonalDetailsHeading)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            // Izmena prezimena
            await pimPage.UpdateLastNameAsync(updatedLastName);

            await Expect(pimPage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            // Povratak na listu i pronalaženje zaposlenog
            await pimPage.OpenAsync();
            await pimPage.SearchByEmployeeIdAsync(employeeId);

            var employeeRow =
                pimPage.EmployeeRowById(employeeId);

            await Expect(employeeRow)
                .ToBeVisibleAsync();

            // Ponovno otvaranje i provera sačuvane izmene
            await pimPage.OpenEmployeeDetailsByIdAsync(employeeId);

            await Expect(pimPage.PersonalDetailsHeading)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            await Expect(pimPage.LastNameInput)
                .ToHaveValueAsync(updatedLastName);
        }
        finally
        {
            await CleanupEmployeeAsync(pimPage, employeeId);
        }
    }

    [Test]
    public async Task TC_PIM_DELETE_001_DeleteEmployee()
    {
        var pimPage = await LoginAndOpenPimAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var firstName = "PIM";
        var middleName = "QA";
        var lastName = $"Delete{uniqueCode}";
        var employeeId = $"Q{uniqueCode}";

        var employeeDeleted = false;

        try
        {
            // Kreiranje privremenog zaposlenog
            await pimPage.OpenAddEmployeeFormAsync();

            await pimPage.CreateEmployeeAsync(
                firstName,
                middleName,
                lastName,
                employeeId
            );

            await Expect(pimPage.PersonalDetailsHeading)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            // Pronalaženje zaposlenog na Employee List stranici
            await pimPage.OpenAsync();
            await pimPage.SearchByEmployeeIdAsync(employeeId);

            var employeeRow =
                pimPage.EmployeeRowById(employeeId);

            await Expect(employeeRow)
                .ToBeVisibleAsync();

            // Brisanje zaposlenog
            await pimPage.DeleteEmployeeByIdAsync(employeeId);
            employeeDeleted = true;

            await Expect(pimPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(employeeRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Čišćenje se izvršava samo ako test nije uspeo da obriše zaposlenog
            if (!employeeDeleted)
            {
                await CleanupEmployeeAsync(pimPage, employeeId);
            }
        }
    }

    [Test]
    public async Task TC_PIM_VALIDATION_001_RequiredFieldsWhenCreatingEmployee()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.OpenAddEmployeeFormAsync();
        await pimPage.SubmitAddEmployeeFormAsync();

        await Expect(pimPage.FirstNameRequiredMessage)
            .ToHaveTextAsync("Required");

        await Expect(pimPage.LastNameRequiredMessage)
            .ToHaveTextAsync("Required");

        // Forma ostaje otvorena jer zaposleni nije kreiran
        await Expect(pimPage.AddEmployeeHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_PIM_VALIDATION_002_DuplicateEmployeeIdShowsError()
    {
        var pimPage = await LoginAndOpenPimAsync();

        await pimPage.OpenAddEmployeeFormAsync();

        await pimPage.FillEmployeeFormAsync(
            "Validation",
            "",
            "Duplicate",
            TestSettings.TestEmployeeId
        );

        // Napuštanje polja pokreće proveru Employee ID-a
        await pimPage.EmployeeIdInput.PressAsync("Tab");

        await Expect(pimPage.DuplicateEmployeeIdMessage)
            .ToHaveTextAsync("Employee Id already exists");

        await Expect(pimPage.AddEmployeeHeading)
            .ToBeVisibleAsync();
    }
}
