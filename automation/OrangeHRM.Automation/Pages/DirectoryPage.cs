using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Directory modul.
/// </summary>
public class DirectoryPage
{
    private readonly IPage _page;

    public DirectoryPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Directory stavka u levom glavnom meniju.
    public ILocator DirectoryMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Directory", Exact = true }
        );

    // Glavni naslov Directory forme.
    // Level 5 ga razlikuje od Directory naslova u gornjem headeru.
    public ILocator DirectoryHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Directory",
                Exact = true,
                Level = 5
            }
        );

    // Autocomplete polje za ime zaposlenog.
    public ILocator EmployeeNameInput =>
        _page.GetByPlaceholder("Type for hints...");

    // Job Title padajuća lista.
    public ILocator JobTitleDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Job Title" })
            .Locator(".oxd-select-text");

    // Search dugme.
    public ILocator SearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    // Reset dugme.
    public ILocator ResetButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Reset", Exact = true }
        );

    // Sve prikazane kartice zaposlenih.
    public ILocator EmployeeCards =>
        _page.Locator(".orangehrm-directory-card");

    // Kartica konkretnog zaposlenog.
    public ILocator EmployeeCard(string employeeName) =>
        EmployeeCards.Filter(
            new() { HasText = employeeName }
        );

    #endregion

    #region Actions

    // Otvara Directory modul.
    public async Task OpenAsync()
    {
        await DirectoryMenu.ClickAsync();

        await DirectoryHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pretražuje zaposlene prema izabranom radnom mestu.
    public async Task SearchByJobTitleAsync(string jobTitle)
    {
        // Otvaramo Job Title padajuću listu.
        await JobTitleDropdown.ClickAsync();

        // Biramo traženo radno mesto.
        await _page.GetByRole(
            AriaRole.Option,
            new()
            {
                Name = jobTitle,
                Exact = true
            }
        ).ClickAsync();

        // Pokrećemo pretragu.
        await SearchButton.ClickAsync();
    }

    // Uklanja filtere i vraća početni spisak zaposlenih.
    public async Task ResetFiltersAsync()
    {
        await ResetButton.ClickAsync();
    }

    #endregion
}