using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Admin/User Management stranicu.
/// Sadrži lokatore elemenata i radnje nad sistemskim korisnicima,
/// bez testnih provera.
/// </summary>
public class AdminPage
{
    private readonly IPage _page;

    public AdminPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Navigacija

    public ILocator AdminMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Admin", Exact = true }
        );

    public ILocator SystemUsersHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "System Users" }
        );

    public ILocator AddButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }
        );

    // Pretraga i tabela korisnika

    public ILocator UsernameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Username" })
            .Locator("input");

    public ILocator SearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    // Metoda-lokator jer svaki put prima drugi username.
    public ILocator UserRow(string username) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = username });

    // Add User forma

    public ILocator AddUserHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add User" }
        );

    public ILocator UserRoleDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "User Role" })
            .Locator(".oxd-select-text");

    public ILocator EmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    public ILocator StatusDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Status" })
            .Locator(".oxd-select-text");

    // Nth(0) bira Password, a Nth(1) Confirm Password.
    public ILocator PasswordInput =>
        _page.Locator("input[type='password']").Nth(0);

    public ILocator ConfirmPasswordInput =>
        _page.Locator("input[type='password']").Nth(1);

    public ILocator SaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Poruke i brisanje

    public ILocator SuccessfullySavedMessage =>
        _page.GetByText(
            "Successfully Saved",
            new() { Exact = true }
        );

    public ILocator DeleteButtonForUser(string username) =>
        UserRow(username)
            .Locator("button:has(i.bi-trash)");

    public ILocator ConfirmDeleteButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Delete" }
        );

    public ILocator SuccessfullyDeletedMessage =>
        _page.GetByText(
            "Successfully Deleted",
            new() { Exact = true }
        );

    public ILocator EditButtonForUser(string username) =>
        UserRow(username)
        .Locator("button:has(i.bi-pencil-fill)");//pronalaze olovku samo u redu traženog korisnika;

    public ILocator EditUserHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Edit User" }
        );

    public ILocator SuccessfullyUpdatedMessage =>
     _page.Locator(".oxd-toast-content")
         .Filter(new() { HasText = "Successfully Updated" });
    #endregion

    // Job dropdown u gornjoj Admin navigaciji.
    public ILocator JobMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Job" });

    // Job Titles opcija iz Job dropdown menija.
    public ILocator JobTitlesLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Job Titles", Exact = true }
        );

    // Employment Status opcija iz Job dropdown menija.
    public ILocator EmploymentStatusLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Employment Status", Exact = true }
        );

    // Organization meni u gornjoj Admin navigaciji.
    public ILocator OrganizationMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Organization" });

    // Structure opcija iz Organization menija.
    public ILocator StructureLink =>
        _page.Locator(".oxd-topbar-body-nav-tab-link")
            .Filter(new() { HasText = "Structure" });

    // Naslov Organization Structure stranice.
    public ILocator OrganizationStructureHeading =>
        _page.GetByText(
            "Organization Structure",
            new() { Exact = true }
        );

    // Checkbox koji kontroliše Edit režim.
    public ILocator OrganizationEditCheckbox =>
        _page.Locator("input[type='checkbox']");

    // Vidljivi deo Edit prekidača.
    public ILocator OrganizationEditSwitch =>
        OrganizationEditCheckbox.Locator(
            "xpath=following-sibling::span[contains(@class,'oxd-switch-input')]"
        );

    // Red organizacione jedinice.
    public ILocator OrganizationUnit(string unitName) =>
     _page.Locator(".oxd-tree-node-content")
         .Filter(new() { HasText = unitName });

    // Vidljivi modal za dodavanje jedinice.
    public ILocator AddOrganizationUnitDialog =>
        _page.Locator("div[role='dialog']:visible")
            .Filter(new() { HasText = "Add Organization Unit" });

    // Polje Unit Id unutar modala.
    public ILocator OrganizationUnitIdInput =>
        AddOrganizationUnitDialog.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Unit Id" })
            .Locator("input");

    // Polje Name unutar modala.
    public ILocator OrganizationUnitNameInput =>
        AddOrganizationUnitDialog.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    // Description unutar modala.
    public ILocator OrganizationUnitDescriptionInput =>
        AddOrganizationUnitDialog.Locator("textarea");

    public ILocator JobTitlesHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Job Titles", Exact = true }
        );

    public ILocator EmploymentStatusHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Employment Status", Exact = true }
        );

    public ILocator JobTitleNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Job Title" })
            .Locator("input");

    public ILocator EmploymentStatusNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    public ILocator JobTitleRow(string jobTitle) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = jobTitle });

    public ILocator EmploymentStatusRow(string statusName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = statusName });

    #region Actions

    // Navigacija

    public async Task OpenAsync()
    {
        await AdminMenu.ClickAsync();
    }

    public async Task OpenAddUserFormAsync()
    {
        await AddButton.ClickAsync();
    }

    // Pretraga

    public async Task SearchByUsernameAsync(string username)
    {
        await UsernameInput.FillAsync(username);
        await SearchButton.ClickAsync();
    }

    // Popunjavanje Add User forme

    public async Task SelectUserRoleAsync(string userRole)
    {
        await UserRoleDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = userRole, Exact = true }
        ).ClickAsync();
    }

    public async Task SelectEmployeeAsync(string employeeName)
    {
        await EmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName }
        ).ClickAsync();
    }

    public async Task SelectStatusAsync(string status)
    {
        await StatusDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = status, Exact = true }
        ).ClickAsync();
    }

    public async Task FillUsernameAsync(string username)
    {
        await UsernameInput.FillAsync(username);
    }

    public async Task FillPasswordsAsync(string password)
    {
        await PasswordInput.FillAsync(password);
        await ConfirmPasswordInput.FillAsync(password);
    }

    //Update

    public async Task OpenEditUserAsync(string username)
    {
        await EditButtonForUser(username).ClickAsync();
    }

    // Čuvanje i brisanje

    public async Task SaveUserAsync()
    {
        await SaveButton.ClickAsync();
    }

    public async Task DeleteUserAsync(string username)
    {
        await DeleteButtonForUser(username).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();
    }

    // Otvara Job Titles listu.
    public async Task OpenJobTitlesAsync()
    {
        await OpenAsync();
        await JobMenu.ClickAsync();
        await JobTitlesLink.ClickAsync();

        await JobTitlesHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Kreira Job Title sa prosleđenim nazivom.
    public async Task CreateJobTitleAsync(string jobTitle)
    {
        await AddButton.ClickAsync();
        await JobTitleNameInput.FillAsync(jobTitle);
        await SaveButton.ClickAsync();
    }

    // Otvara Employment Status listu.
    public async Task OpenEmploymentStatusesAsync()
    {
        await OpenAsync();
        await JobMenu.ClickAsync();
        await EmploymentStatusLink.ClickAsync();

        await EmploymentStatusHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Kreira Employment Status sa prosleđenim nazivom.
    public async Task CreateEmploymentStatusAsync(string statusName)
    {
        await AddButton.ClickAsync();
        await EmploymentStatusNameInput.FillAsync(statusName);
        await SaveButton.ClickAsync();
    }

    // Otvara Admin Organization Structure stranicu.
    public async Task OpenOrganizationStructureAsync()
    {
        await OpenAsync();

        await OrganizationMenu.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await OrganizationMenu.ClickAsync();
        await StructureLink.ClickAsync();

        await OrganizationStructureHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Kreira novu organizacionu jedinicu ispod glavne organizacije.
    public async Task CreateOrganizationUnitAsync(
        string unitId,
        string unitName,
        string description)
    {
        if (!await OrganizationEditCheckbox.IsCheckedAsync())
        {
            await OrganizationEditSwitch.ClickAsync();
        }

        await _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }
        ).Last.ClickAsync();

        await AddOrganizationUnitDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await OrganizationUnitIdInput.FillAsync(unitId);
        await OrganizationUnitNameInput.FillAsync(unitName);
        await OrganizationUnitDescriptionInput.FillAsync(description);

        await AddOrganizationUnitDialog.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        ).ClickAsync();

        await AddOrganizationUnitDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        await OrganizationUnit(unitName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    #endregion
}