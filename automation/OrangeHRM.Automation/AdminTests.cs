using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

/// <summary>
/// Automatizovani Playwright/NUnit testovi Admin modula.
/// Proveravaju pristup i upravljanje sistemskim korisnicima.
/// </summary>
[TestFixture]
public class AdminTests : PageTest
{
    private async Task<AdminPage> LoginAndOpenAdminAsync()
    {
        var loginPage = new LoginPage(Page);
        var adminPage = new AdminPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await adminPage.OpenAsync();

        return adminPage;
    }
    /*Metoda LoginAndOpenAdminAsync() sprečava da u svakom Admin testu ponavljamo isti kod za prijavu i otvaranje stranice.*/
    [Test]
    public async Task TC_ADMIN_SMOKE_001_AdminCanOpenUserManagement()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        await Expect(adminPage.SystemUsersHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_ADMIN_READ_001_SearchExistingUser()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        await adminPage.SearchByUsernameAsync(
            TestSettings.AdminUsername
        );

        await Expect(
            adminPage.UserRow(TestSettings.AdminUsername)
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_ADMIN_CREATE_FORM_001_AddUserFormAcceptsRequiredSelections()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        await adminPage.OpenAddUserFormAsync();

        await Expect(adminPage.AddUserHeading)
            .ToBeVisibleAsync();

        await adminPage.SelectUserRoleAsync("ESS");

        await Expect(adminPage.UserRoleDropdown)
            .ToContainTextAsync("ESS");

        await adminPage.SelectEmployeeAsync(
            TestSettings.TestEmployeeName
        );
        await Expect(adminPage.EmployeeNameInput)
            .ToHaveValueAsync(TestSettings.TestEmployeeName);
        await adminPage.SelectStatusAsync("Enabled");

        await Expect(adminPage.StatusDropdown)
            .ToContainTextAsync("Enabled");
    }
}
/*adminPage.EmployeeNameInput — pronalazi polje Employee Name.
          Expect(...) — govori da želimo nešto da proverimo.
          ToHaveValueAsync(...) — proverava sadržaj polja.
          TestSettings.TestEmployeeName — očekivana vrednost iz .env.
          await — čeka da OrangeHRM završi izbor zaposlenog.*/