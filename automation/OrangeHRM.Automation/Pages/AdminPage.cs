
/* <summary>
Page Object Model za Admin/User Management stranicu.
Sadrži lokatore elemenata i radnje koje se mogu izvršiti
nad korisnicima, bez samih testnih provera.
</summary> */

using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

public class AdminPage
{
    private readonly IPage _page;

    public AdminPage(IPage page)
    {
        _page = page;
    }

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

    public ILocator UsernameInput =>
        _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Username" })
        .Locator("input");

    public ILocator SearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    public ILocator AddUserHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add User" });

    //UserRow je metoda jer svaki put možemo proslediti drugo korisničko ime.
    public ILocator UserRow(string username) =>
        _page.Locator(".oxd-table-card")
        .Filter(new() { HasText = username });

    public async Task SearchByUsernameAsync(string username)
    {
        await UsernameInput.FillAsync(username);
        await SearchButton.ClickAsync();
    }

    public ILocator AddButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add"});

    public async Task OpenAsync()
    {
        await AdminMenu.ClickAsync();
    }

    public async Task OpenAddUserFormAsync()
    {
        await AddButton.ClickAsync();
    }


    /*pronalazi sve grupe polja;
     zadržava grupu koja sadrži tekst User Role;
     unutar nje pronalazi OrangeHRM padajuću listu .oxd-select-text.*/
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

    //Sada dodajemo metodu koja bira vrednost iz User Role liste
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
}

/*PageTest daje Page → AdminPage čuva Page u _page
→ AdminMenu pronalazi link → OpenAsync klikće link
→ test proverava System Users naslov*/
