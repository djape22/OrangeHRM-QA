using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class DashboardTests : PageTest
{
    [Test]
    public async Task TC_DASHBOARD_SMOKE_001_AdminCanViewDashboardWidgets()
    {
        var loginPage = new LoginPage(Page);
        var dashboardPage = new DashboardPage(Page);

        // Prijavljujemo se administratorskim nalogom.
        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        // Eksplicitno otvaramo Dashboard.
        await dashboardPage.OpenAsync();

        // Proveravamo glavni naslov stranice.
        await Expect(dashboardPage.DashboardHeading)
            .ToBeVisibleAsync();

        // Proveravamo da su svi očekivani widgeti prikazani.
        await Expect(dashboardPage.TimeAtWorkWidget)
            .ToBeVisibleAsync();

        await Expect(dashboardPage.MyActionsWidget)
            .ToBeVisibleAsync();

        await Expect(dashboardPage.QuickLaunchWidget)
            .ToBeVisibleAsync();

        await Expect(dashboardPage.BuzzLatestPostsWidget)
            .ToBeVisibleAsync();

        await Expect(dashboardPage.EmployeesOnLeaveTodayWidget)
            .ToBeVisibleAsync();

        await Expect(
            dashboardPage.EmployeeDistributionBySubUnitWidget
        ).ToBeVisibleAsync();

        await Expect(
            dashboardPage.EmployeeDistributionByLocationWidget
        ).ToBeVisibleAsync();
    }

    [TestCase("Assign Leave", "Assign Leave")]
    [TestCase("Leave List", "Leave List")]
    [TestCase("Timesheets", "Select Employee")]
    [TestCase("Apply Leave", "Apply Leave")]
    [TestCase("My Leave", "My Leave List")]
    [TestCase("My Timesheet", "My Timesheet")]
    public async Task
    TC_DASHBOARD_QUICK_LAUNCH_001_ShortcutOpensExpectedPage(
        string shortcutName,
        string expectedHeading)
    {
        var loginPage = new LoginPage(Page);
        var dashboardPage = new DashboardPage(Page);

        // Prijavljujemo se administratorskim nalogom.
        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        // Otvaramo Dashboard pre korišćenja prečice.
        await dashboardPage.OpenAsync();

        // Klikćemo izabranu Quick Launch prečicu.
        await dashboardPage.OpenQuickLaunchShortcutAsync(
            shortcutName
        );

        // Proveravamo da je otvorena odgovarajuća stranica.
        await Expect(
            dashboardPage.PageHeading(expectedHeading)
        ).ToBeVisibleAsync(
            new() { Timeout = 10000 }
        );
    }
}