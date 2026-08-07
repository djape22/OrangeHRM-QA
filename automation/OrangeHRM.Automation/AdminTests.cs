using Microsoft.Playwright;
using Microsoft.Playwright.NUnit; /// PageTest: pokretanje Playwright browsera;novu stranicu/karticu za test;svojstvo Page;pripremu i zatvaranje browsera;povezivanje sa NUnit testovima.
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
    public async Task TC_ADMIN_CREATE_001_CreateSystemUser()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        var testUsername = $"qa.auto.{DateTime.UtcNow:yyyyMMddHHmmss}";

        var testPassword = $"Qa!{Guid.NewGuid():N}"; ///Guid.NewGuid() svaki put pravi novu nasumičnu vrednost. Lozinka postoji samo tokom testa i ne čuva se u C# kodu ili GitHubu.

        await adminPage.OpenAddUserFormAsync();

        await Expect(adminPage.AddUserHeading)
            .ToBeVisibleAsync();

        await adminPage.SelectUserRoleAsync("ESS");

        await Expect(adminPage.UserRoleDropdown)
            .ToContainTextAsync("ESS");

        await adminPage.SelectEmployeeAsync(
            TestSettings.TestEmployeeName);

        await Expect(adminPage.EmployeeNameInput)
            .ToHaveValueAsync(TestSettings.TestEmployeeName);

        await adminPage.SelectStatusAsync("Enabled");

        await Expect(adminPage.StatusDropdown)
            .ToContainTextAsync("Enabled");

        await adminPage.FillUsernameAsync(testUsername);

        await Expect(adminPage.UsernameInput)
            .ToHaveValueAsync(testUsername);

        await adminPage.FillPasswordsAsync(testPassword);

        await Expect(adminPage.PasswordInput)
            .ToHaveValueAsync(testPassword);

        await Expect(adminPage.ConfirmPasswordInput)
            .ToHaveValueAsync(testPassword);

        await adminPage.SaveUserAsync();

        await Expect(adminPage.SuccessfullySavedMessage)
            .ToBeVisibleAsync();

        await adminPage.SearchByUsernameAsync(testUsername);

        await Expect(adminPage.UserRow(testUsername))
            .ToBeVisibleAsync();

        await adminPage.DeleteUserAsync(testUsername);

        await Expect(adminPage.SuccessfullyDeletedMessage)
            .ToBeVisibleAsync();

        await Expect(adminPage.UserRow(testUsername))
            .ToHaveCountAsync(0);   ///proverava da više ne postoji nijedan red sa tim username-om.
    }

    [Test]
    public async Task TC_ADMIN_UPDATE_001_DisableSystemUser()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        var testUsername =
            $"qa.auto.update.{DateTime.UtcNow:yyyyMMddHHmmss}";

        var testPassword =
            $"Qa!{Guid.NewGuid():N}";

        // Kreiranje aktivnog korisnika
        await adminPage.OpenAddUserFormAsync();
        await adminPage.SelectUserRoleAsync("ESS");
        await adminPage.SelectEmployeeAsync(
            TestSettings.TestEmployeeName
        );
        await adminPage.SelectStatusAsync("Enabled");
        await adminPage.FillUsernameAsync(testUsername);
        await adminPage.FillPasswordsAsync(testPassword);
        await adminPage.SaveUserAsync();

        await Expect(adminPage.SuccessfullySavedMessage)
            .ToBeVisibleAsync();

        // Otvaranje korisnika za izmenu
        await adminPage.SearchByUsernameAsync(testUsername);
        await adminPage.OpenEditUserAsync(testUsername);

        await Expect(adminPage.EditUserHeading)
            .ToBeVisibleAsync();

        // UPDATE: Enabled → Disabled
        await adminPage.SelectStatusAsync("Disabled");
        await adminPage.SaveUserAsync();

        await Expect(adminPage.SystemUsersHeading)
            .ToBeVisibleAsync(new() { Timeout = 10000 });

        // Provera sačuvane izmene
        await adminPage.SearchByUsernameAsync(testUsername);

        await Expect(adminPage.UserRow(testUsername))
            .ToContainTextAsync("Disabled");

        // Čišćenje testnog korisnika
        await adminPage.DeleteUserAsync(testUsername);

        await Expect(adminPage.SuccessfullyDeletedMessage)
            .ToBeVisibleAsync();

        await Expect(adminPage.UserRow(testUsername))
            .ToHaveCountAsync(0);
    }

    [Test]
    public async Task TC_ADMIN_DELETE_001_DeleteSystemUser()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        var testUsername =
            $"qa.auto.delete.{DateTime.UtcNow:yyyyMMddHHmmss}";

        var testPassword =
            $"Qa!{Guid.NewGuid():N}";

        // Priprema: kreiranje privremenog korisnika
        await adminPage.OpenAddUserFormAsync();
        await adminPage.SelectUserRoleAsync("ESS");
        await adminPage.SelectEmployeeAsync(
            TestSettings.TestEmployeeName
        );
        await adminPage.SelectStatusAsync("Enabled");
        await adminPage.FillUsernameAsync(testUsername);
        await adminPage.FillPasswordsAsync(testPassword);
        await adminPage.SaveUserAsync();

        await Expect(adminPage.SuccessfullySavedMessage)
            .ToBeVisibleAsync();

        // Provera da korisnik postoji
        await adminPage.SearchByUsernameAsync(testUsername);

        await Expect(adminPage.UserRow(testUsername))
            .ToBeVisibleAsync();

        // DELETE
        await adminPage.DeleteUserAsync(testUsername);

        await Expect(adminPage.SuccessfullyDeletedMessage)
            .ToBeVisibleAsync();

        // Provera da korisnik više ne postoji
        await Expect(adminPage.UserRow(testUsername))
            .ToHaveCountAsync(0);
    }
}
/*adminPage.EmployeeNameInput — pronalazi polje Employee Name.
          Expect(...) — govori da želimo nešto da proverimo.
          ToHaveValueAsync(...) — proverava sadržaj polja.
          TestSettings.TestEmployeeName — očekivana vrednost iz .env.
          await — čeka da OrangeHRM završi izbor zaposlenog.*/