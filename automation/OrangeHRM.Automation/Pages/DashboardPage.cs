using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

public class DashboardPage
{
    private readonly IPage _page;

    public DashboardPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Dashboard stavka u levom glavnom meniju.
    public ILocator DashboardMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Dashboard", Exact = true }
        );

    // Glavni naslov Dashboard stranice.
    public ILocator DashboardHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Dashboard", Exact = true }
        );

    // Kartica sa podacima o radnom vremenu.
    public ILocator TimeAtWorkWidget =>
        _page.GetByText(
            "Time at Work",
            new() { Exact = true }
        );

    // Kartica sa akcijama koje čekaju korisnika.
    public ILocator MyActionsWidget =>
        _page.GetByText(
            "My Actions",
            new() { Exact = true }
        );

    // Kartica sa prečicama do često korišćenih funkcija.
    public ILocator QuickLaunchWidget =>
        _page.GetByText(
            "Quick Launch",
            new() { Exact = true }
        );

    // Kartica sa najnovijim Buzz objavama.
    public ILocator BuzzLatestPostsWidget =>
        _page.GetByText(
            "Buzz Latest Posts",
            new() { Exact = true }
        );

    // Kartica sa zaposlenima koji su danas odsutni.
    public ILocator EmployeesOnLeaveTodayWidget =>
        _page.GetByText(
            "Employees on Leave Today",
            new() { Exact = true }
        );

    // Grafikon raspodele zaposlenih prema organizacionoj jedinici.
    public ILocator EmployeeDistributionBySubUnitWidget =>
        _page.GetByText(
            "Employee Distribution by Sub Unit",
            new() { Exact = true }
        );

    // Grafikon raspodele zaposlenih prema lokaciji.
    public ILocator EmployeeDistributionByLocationWidget =>
        _page.GetByText(
            "Employee Distribution by Location",
            new() { Exact = true }
        );

    // Korisnički meni u gornjem desnom uglu.
    public ILocator UserMenu =>
        _page.Locator(".oxd-userdropdown-tab");

    // Logout stavka iz korisničkog padajućeg menija.
    public ILocator LogoutLink =>
        _page.Locator("a[href*='/auth/logout']");

    // Pronalazi Quick Launch dugme prema nazivu prečice.
    public ILocator QuickLaunchShortcut(string shortcutName) =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = shortcutName, Exact = true }
        );

    // Pronalazi naslov stranice otvorene preko Quick Launch prečice.
    public ILocator PageHeading(string headingName) =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = headingName, Exact = true }
        );

    #endregion

    #region Actions

    // Otvara Dashboard preko levog navigacionog menija.
    public async Task OpenAsync()
    {
        await DashboardMenu.ClickAsync();

        await DashboardHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    public async Task LogoutAsync()
    {
        await UserMenu.ClickAsync();
        await LogoutLink.ClickAsync();
    }

    // Otvara izabranu Quick Launch prečicu.
    public async Task OpenQuickLaunchShortcutAsync(
        string shortcutName)
    {
        await QuickLaunchShortcut(shortcutName).ClickAsync();
    }

    #endregion
}