using Microsoft.Playwright;
using OrangeHRM.Automation.Configuration;

namespace OrangeHRM.Automation.Pages;

public class DashboardPage
{
    private readonly IPage _page;

    public DashboardPage(IPage page)
    {
        _page = page;
    }

    public ILocator DashboardHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Dashboard" }
        );

    public ILocator UserMenu =>
    _page.Locator(".oxd-userdropdown-tab");

    public ILocator LogoutLink =>
    _page.Locator("a[href*='/auth/logout']");

    public async Task LogoutAsync()
    {
        await UserMenu.ClickAsync();
        await LogoutLink.ClickAsync();
    }
}