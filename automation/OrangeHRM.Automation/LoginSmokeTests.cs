using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace OrangeHRM.Automation;

[TestFixture]
public class LoginSmokeTests : PageTest
{
    [Test]
    public async Task TC_AUTH_SMOKE_001_LoginPageIsDisplayed()
    {
        await Page.GotoAsync(
            "http://localhost:8080/web/index.php/auth/login"
        );

        await Expect(
            Page.Locator("input[name='username']")
        ).ToBeVisibleAsync();

        await Expect(
            Page.Locator("input[name='password']")
        ).ToBeVisibleAsync();

        await Expect(
            Page.GetByRole(
                AriaRole.Button,
                new() { Name = "Login" }
            )
        ).ToBeVisibleAsync();
    }
}

/*otvara OrangeHRM stranicu za prijavu;
proverava polje za korisničko ime;
proverava polje za lozinku;
proverava dugme Login.

Bez await, test bi mogao da proverava elemente pre nego što ih browser učita, što bi izazivalo nepouzdane FAIL rezultate.
Važno: async ne znači automatski da testovi rade paralelno — samo omogućava pravilno čekanje operacija.
 */
