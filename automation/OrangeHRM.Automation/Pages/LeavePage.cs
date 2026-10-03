using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Leave modul.
/// </summary>
public class LeavePage
{
    private readonly IPage _page;

    public LeavePage(IPage page)
    {
        _page = page;
    }

    #region Locators

    public ILocator LeaveMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Leave", Exact = true }
        );

    public ILocator LeaveListLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Leave List", Exact = true }
        );

    public ILocator LeaveListHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Leave List", Exact = true }
        );

    public ILocator ConfigureMenu =>
    _page.Locator(".oxd-topbar-body-nav-tab-item")
        .Filter(new() { HasText = "Configure" });

    public ILocator LeaveTypesLink =>
     _page.Locator(".oxd-topbar-body-nav-tab-link")
         .Filter(new() { HasText = "Leave Types" });

    public ILocator LeaveTypesHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Leave Types", Exact = true }
        );

    public ILocator AddButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }
        );

    public ILocator LeaveTypeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    public ILocator SaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    public ILocator SuccessfullySavedMessage =>
        _page.GetByText(
            "Successfully Saved",
            new() { Exact = true }
        );

    public ILocator SuccessfullyDeletedMessage =>
        _page.GetByText(
            "Successfully Deleted",
            new() { Exact = true }
        );

    public ILocator ConfirmDeleteButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Delete" }
        );

    public ILocator LeaveTypeRow(string leaveTypeName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = leaveTypeName });

    public ILocator DeleteButtonForLeaveType(string leaveTypeName) =>
        LeaveTypeRow(leaveTypeName)
            .Locator("button:has(i.bi-trash)");

    // Gornji Entitlements meni koji otvara padajuću listu.
    public ILocator EntitlementsMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Entitlements" });

    // Stavka Employee Entitlements unutar padajućeg menija.
    public ILocator EmployeeEntitlementsLink =>
        _page.Locator(".oxd-topbar-body-nav-tab-link")
            .Filter(new() { HasText = "Employee Entitlements" });

    // Naslov stranice na kojoj pretražujemo dodeljena prava.
    public ILocator LeaveEntitlementsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Leave Entitlements", Exact = true }
        );

    // Polje za unos i izbor zaposlenog.
    public ILocator EntitlementEmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Padajuća lista za izbor vrste odsustva.
    public ILocator EntitlementLeaveTypeDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Leave Type" })
            .Locator(".oxd-select-text");

    // Search dugme na Leave Entitlements stranici.
    public ILocator EntitlementSearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    // Pronalazi red tabele koji sadrži traženi Leave Type.
    public ILocator EntitlementRow(string leaveType) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = leaveType });

    // Pronalazi prikaz ukupnog broja dodeljenih dana.
    public ILocator TotalEntitlement(string days) =>
        _page.GetByText(
            $"Total {days} Day(s)",
            new() { Exact = true }
        );
    #endregion

    #region Actions

    public async Task OpenLeaveListAsync()
    {
        await LeaveMenu.ClickAsync();
        await LeaveListLink.ClickAsync();
    }

    public async Task OpenLeaveTypesAsync()
    {
        await ConfigureMenu.ClickAsync();
        await LeaveTypesLink.ClickAsync();
    }

    public async Task OpenAddLeaveTypeFormAsync()
    {
        await AddButton.ClickAsync();
    }

    public async Task CreateLeaveTypeAsync(string leaveTypeName)
    {
        await LeaveTypeNameInput.FillAsync(leaveTypeName);
        await SaveButton.ClickAsync();
    }

    public async Task DeleteLeaveTypeAsync(string leaveTypeName)
    {
        await DeleteButtonForLeaveType(leaveTypeName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await LeaveTypeRow(leaveTypeName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Entitlements meni i bira Employee Entitlements.
    public async Task OpenEmployeeEntitlementsAsync()
    {
        await EntitlementsMenu.ClickAsync();
        await EmployeeEntitlementsLink.ClickAsync();
    }

    // Pretražuje entitlement određenog zaposlenog i Leave Type-a.
    public async Task SearchEmployeeEntitlementsAsync(
        string employeeName,
        string leaveType)
    {
        // Unosimo zaposlenog i biramo ga iz autocomplete liste.
        await EntitlementEmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName, Exact = true }
        ).ClickAsync();

        // Otvaramo Leave Type listu i biramo željenu vrednost.
        await EntitlementLeaveTypeDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = leaveType, Exact = true }
        ).ClickAsync();

        // Pokrećemo pretragu.
        await EntitlementSearchButton.ClickAsync();
    }
    #endregion
}