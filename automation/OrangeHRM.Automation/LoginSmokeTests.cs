using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class LoginSmokeTests : PageTest
{
    [Test]
    public async Task TC_AUTH_SMOKE_001_LoginPageIsDisplayed()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.OpenAsync();

        await Expect(loginPage.UsernameInput).ToBeVisibleAsync();
        await Expect(loginPage.PasswordInput).ToBeVisibleAsync();
        await Expect(loginPage.LoginButton).ToBeVisibleAsync();
    }
    [Test]/*Koristimo namerno pogresnu testnu lozinku*/
    public async Task TC_AUTH_002_InvalidPasswordShowsGenericError()
    {
        var loginPage = new LoginPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            "qaadmin",
            "DefinitelyWrongPassword_123!"
        );

        await Expect(
            loginPage.InvalidCredentialsMessage
        ).ToBeVisibleAsync();
    }
}

/*otvara OrangeHRM stranicu za prijavu;
proverava polje za korisničko ime;
proverava polje za lozinku;
proverava dugme Login. Sve to radi iz LoginPage.cs stranice

Bez await, test bi mogao da proverava elemente pre nego što ih browser učita, što bi izazivalo nepouzdane FAIL rezultate.
Važno: async ne znači automatski da testovi rade paralelno — samo omogućava pravilno čekanje operacija.
 */
