using OrangeHRM.Automation.Configuration;
using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public static string LoginUrl =>
     $"{TestSettings.BaseUrl.TrimEnd('/')}/web/index.php/auth/login"; //Ovde se URL uspesno cita iz .env fajla

    public LoginPage(IPage page)
    {
        _page = page;
    }

    public ILocator UsernameInput =>
        _page.Locator("input[name='username']");

    public ILocator PasswordInput =>
        _page.Locator("input[name='password']");

    public ILocator LoginButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Login" }
        );

    public ILocator InvalidCredentialsMessage =>
        _page.GetByText("Invalid credentials");

    public async Task OpenAsync()
    {
        await _page.GotoAsync(LoginUrl);
    }

    public async Task LoginAsync(
        string username,
        string password
    )
    {
        await UsernameInput.FillAsync(username);
        await PasswordInput.FillAsync(password);
        await LoginButton.ClickAsync();
    }
}
/*Kod LoginPage.cs predstavlja stranicu za prijavu u OrangeHRM:

čuva adresu login stranice;
pronalazi polja za korisničko ime i lozinku, dugme Login i poruku o pogrešnim kredencijalima;
OpenAsync() otvara login stranicu;
LoginAsync() unosi korisničko ime i lozinku i klikće na Login.

Time smo napravili Page Object Model: detalji login stranice nalaze se na jednom mestu, pa ih različiti testovi mogu ponovo koristiti.*/