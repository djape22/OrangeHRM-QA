using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class LoginSmokeTests : PageTest
{
    // Proverava da login stranica sadrži osnovne elemente.
    [Test]
    public async Task TC_AUTH_SMOKE_001_LoginPageIsDisplayed()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.OpenAsync();

        await Expect(loginPage.UsernameInput)
            .ToBeVisibleAsync();

        await Expect(loginPage.PasswordInput)
            .ToBeVisibleAsync();

        await Expect(loginPage.LoginButton)
            .ToBeVisibleAsync();
    }

    // Koristi namerno pogrešnu lozinku.
    [Test]
    public async Task TC_AUTH_002_InvalidPasswordShowsGenericError()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            "qaadmin",
            "DefinitelyWrongPassword_123!"
        );

        await Expect(loginPage.InvalidCredentialsMessage)
            .ToBeVisibleAsync();
    }

    // Pravi kredencijali se bezbedno čitaju iz lokalnog .env fajla.
    [Test]
    public async Task TC_AUTH_001_ValidCredentialsOpenDashboard()
    {
        var loginPage = new LoginPage(Page);
        var dashboardPage = new DashboardPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await Expect(dashboardPage.DashboardHeading)
            .ToBeVisibleAsync();
    }
    // Nepostojeći korisnik dobija istu generičku poruku.
    [Test]
    public async Task TC_AUTH_003_UnknownUsernameShowsGenericError()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            "user_that_does_not_exist_qa",
            "DefinitelyWrongPassword_123!"
        );

        await Expect(loginPage.InvalidCredentialsMessage)
            .ToBeVisibleAsync();
    }
    // Provera Logouta
    [Test]
    public async Task TC_AUTH_LOGOUT_001_LogoutReturnsToLoginPage()
    {
        var loginPage = new LoginPage(Page);
        var dashboardPage = new DashboardPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await Expect(dashboardPage.DashboardHeading)
            .ToBeVisibleAsync();

        await dashboardPage.LogoutAsync();

        await Expect(loginPage.LoginButton)
            .ToBeVisibleAsync();
    }
}

/*otvara OrangeHRM stranicu za prijavu;
proverava polje za korisničko ime;
proverava polje za lozinku;
proverava dugme Login. Sve to radi iz LoginPage.cs stranice

Bez await, test bi mogao da proverava elemente pre nego što ih browser učita, što bi izazivalo nepouzdane FAIL rezultate.
Važno: async ne znači automatski da testovi rade paralelno — samo omogućava pravilno čekanje operacija.
 */
