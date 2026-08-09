using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za PIM modul.
/// Sadrži lokatore i akcije nad evidencijom zaposlenih.
/// </summary>
public class PimPage
{
    private readonly IPage _page;

    public PimPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    public ILocator PimMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "PIM", Exact = true }
        );

    public ILocator EmployeeInformationHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Employee Information" }
        );

    #endregion

    #region Actions

    public async Task OpenAsync()
    {
        await PimMenu.ClickAsync();
    }

    #endregion
}