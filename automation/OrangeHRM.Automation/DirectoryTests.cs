using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class DirectoryTests : PageTest
{
    private async Task<DirectoryPage> LoginAndOpenDirectoryAsync()
    {
        var loginPage = new LoginPage(Page);
        var directoryPage = new DirectoryPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await directoryPage.OpenAsync();

        return directoryPage;
    }

    [Test]
    public async Task TC_DIRECTORY_SMOKE_001_AdminCanOpenDirectory()
    {
        var directoryPage =
            await LoginAndOpenDirectoryAsync();

        // Proveravamo da je otvorena prava stranica.
        await Expect(directoryPage.DirectoryHeading)
            .ToBeVisibleAsync();

        // Kartice se učitavaju naknadno preko API-ja,
        // zato prvo čekamo da se pojavi bar jedna kartica.
        await Expect(directoryPage.EmployeeCards.First)
            .ToBeVisibleAsync(
                new() { Timeout = 10000 }
            );

        var employeeCount =
            await directoryPage.EmployeeCards.CountAsync();

        Assert.That(
            employeeCount,
            Is.GreaterThan(0),
            "Directory nije prikazao nijednog zaposlenog."
        );
    }

    [Test]
    public async Task
        TC_DIRECTORY_SEARCH_001_SearchEmployeeAndResetFilters()
    {
        var directoryPage =
            await LoginAndOpenDirectoryAsync();

        await Expect(directoryPage.EmployeeCards.First)
     .ToBeVisibleAsync(
         new() { Timeout = 10000 }
     );

        // Tek nakon učitavanja pamtimo početni broj kartica.
        var initialEmployeeCount =
            await directoryPage.EmployeeCards.CountAsync();

        await directoryPage.SearchByJobTitleAsync(
        TestSettings.TestJobTitle
     );

        var employeeCard =
            directoryPage.EmployeeCard(
                TestSettings.TestEmployeeName
            );

        // Očekujemo samo jednog pronađenog zaposlenog.
        await Expect(directoryPage.EmployeeCards)
            .ToHaveCountAsync(1);

        await Expect(employeeCard)
            .ToBeVisibleAsync();

        // Proveravamo poslovne podatke unutar kartice.
        await Expect(employeeCard)
            .ToContainTextAsync(
                TestSettings.TestJobTitle
            );

        await Expect(employeeCard)
            .ToContainTextAsync(
                TestSettings.TestSubUnit
            );

        // Uklanjamo filtere.
        await directoryPage.ResetFiltersAsync();

        // Početni broj zaposlenih treba ponovo da se prikaže.
        await Expect(directoryPage.EmployeeCards)
            .ToHaveCountAsync(initialEmployeeCount);
    }
}