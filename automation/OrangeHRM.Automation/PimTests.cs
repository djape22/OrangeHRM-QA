using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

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
}
