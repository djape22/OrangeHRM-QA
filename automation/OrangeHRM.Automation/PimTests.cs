using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;
/*prijavljuje administratora;
otvara PIM modul;
proverava naslov Employee Information.*/
[TestFixture]
public class PimTests : PageTest
{
    [Test]
    public async Task TC_PIM_SMOKE_001_AdminCanOpenEmployeeList()
    {
        var loginPage = new LoginPage(Page);
        var pimPage = new PimPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await pimPage.OpenAsync();

        await Expect(pimPage.EmployeeInformationHeading)
            .ToBeVisibleAsync();
    }
}
