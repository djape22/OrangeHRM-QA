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

    private async Task CleanupUserAsync(
     AdminPage adminPage,
     string username)
    {
        await adminPage.OpenAsync();
        await adminPage.SearchByUsernameAsync(username);

        var userRow = adminPage.UserRow(username);

        try
        {
            await userRow.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });
        }
        catch (System.TimeoutException)
        {
            return;
        }

        await adminPage.DeleteUserAsync(username);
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

        // Guid.NewGuid() pravi novu nasumičnu lozinku koja postoji samo tokom testa.
        // await čeka završetak asinhrone operacije pre nastavka testa.

        var testPassword = $"Qa!{Guid.NewGuid():N}";
        try
        {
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

            await adminPage.FillUsernameAsync(testUsername);

            await Expect(adminPage.UsernameInput)
                .ToHaveValueAsync(testUsername);

            await adminPage.FillPasswordsAsync(testPassword);
            await adminPage.SaveUserAsync();

            await Expect(adminPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            await adminPage.SearchByUsernameAsync(testUsername);

            await Expect(adminPage.UserRow(testUsername))
                .ToBeVisibleAsync();
        }
        finally
        {
            await CleanupUserAsync(adminPage, testUsername);
        }
    }

    [Test]
    public async Task TC_ADMIN_UPDATE_001_DisableSystemUser()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        var testUsername =
            $"qa.auto.update.{DateTime.UtcNow:yyyyMMddHHmmss}";

        var testPassword =
            $"Qa!{Guid.NewGuid():N}";

        try
        {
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
        }
        /*privremeni korisnik obriše čak i ako test padne. Koristimo finally, jer se taj blok izvršava i posle PASS i posle FAIL*/
        finally
        {
            await CleanupUserAsync(adminPage, testUsername); ///try proverava Update;finally čisti testne podatke;
        }
    }

    /*Ako glavno brisanje uspe, CleanupUserAsync() neće pronaći korisnika i neće uraditi ništa. Ako test padne pre brisanja, finally će pokušati da ukloni preostalog korisnika.*/
    [Test]
    public async Task TC_ADMIN_DELETE_001_DeleteSystemUser()
    {
        var adminPage = await LoginAndOpenAdminAsync();

        var testUsername =
            $"qa.auto.delete.{DateTime.UtcNow:yyyyMMddHHmmss}";

        var testPassword =
            $"Qa!{Guid.NewGuid():N}";

        try
        {
            // Priprema testnog korisnika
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

            await adminPage.SearchByUsernameAsync(testUsername);

            await Expect(adminPage.UserRow(testUsername))
                .ToBeVisibleAsync();

            // DELETE test
            await adminPage.DeleteUserAsync(testUsername);

            await Expect(adminPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(adminPage.UserRow(testUsername))
                .ToHaveCountAsync(0);
        }
        finally
        {
            await CleanupUserAsync(adminPage, testUsername);
        }
    }


}
/*adminPage.EmployeeNameInput — pronalazi polje Employee Name.
          Expect(...) — govori da želimo nešto da proverimo.
          ToHaveValueAsync(...) — proverava sadržaj polja.
          TestSettings.TestEmployeeName — očekivana vrednost iz .env.
          await — čeka da OrangeHRM završi izbor zaposlenog.*/