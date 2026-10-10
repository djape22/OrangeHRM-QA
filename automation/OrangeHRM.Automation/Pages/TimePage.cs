using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Time modul.
/// Sadrži lokatore i akcije za Timesheets, Customers i kasnije Projects.
/// </summary>
public class TimePage
{
    private readonly IPage _page;

    public TimePage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Time stavka u levom glavnom meniju.
    public ILocator TimeMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Time", Exact = true }
        );

    // Naslov početnog dela Employee Timesheets stranice.
    public ILocator SelectEmployeeHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Select Employee", Exact = true }
        );

    // Project Info dropdown u gornjoj navigaciji.
    public ILocator ProjectInfoMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Project Info" });

    // Customers stavka iz Project Info dropdown menija.
    public ILocator CustomersLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Customers", Exact = true }
        );

    // Naslov Customers stranice.
    public ILocator CustomersHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Customers", Exact = true }
        );

    // Dugme za otvaranje Add Customer forme.
    public ILocator AddButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }
        );

    // Naslov Add Customer forme.
    public ILocator AddCustomerHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Customer", Exact = true }
        );

    // Obavezno polje Name.
    public ILocator CustomerNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    // Opciono polje Description.
    public ILocator CustomerDescriptionInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Description" })
            .Locator("textarea");

    // Dugme koje čuva kupca.
    public ILocator SaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Validaciona poruka za prazno obavezno polje.
    public ILocator RequiredMessage =>
        _page.GetByText(
            "Required",
            new() { Exact = true }
        );

    // Toast poruka posle uspešnog čuvanja.
    public ILocator SuccessfullySavedMessage =>
        _page.GetByText(
            "Successfully Saved",
            new() { Exact = true }
        );

    // Toast poruka posle uspešnog brisanja.
    public ILocator SuccessfullyDeletedMessage =>
        _page.GetByText(
            "Successfully Deleted",
            new() { Exact = true }
        );

    // Red tabele koji sadrži određenog kupca.
    public ILocator CustomerRow(string customerName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = customerName });

    // Ikonica korpe u redu konkretnog kupca.
    public ILocator DeleteButtonForCustomer(string customerName) =>
        CustomerRow(customerName)
            .Locator("button:has(i.bi-trash)");

    // Potvrda trajnog brisanja u modalnom prozoru.
    public ILocator ConfirmDeleteButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Delete" }
        );

    // Projects stavka iz Project Info dropdown menija.
    public ILocator ProjectsLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Projects", Exact = true }
        );

    // Naslov stranice sa projektima.
    public ILocator ProjectsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Projects", Exact = true }
        );

    // Naslov forme za kreiranje projekta.
    public ILocator AddProjectHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Project", Exact = true }
        );

    // Prvo polje u Add Project formi predstavlja Name.
    // Koristimo prvi grid element jer i Customer Name sadrži reč Name.
    public ILocator ProjectNameInput =>
        _page.Locator(".oxd-form .oxd-grid-item")
            .Nth(0)
            .Locator("input");

    // Obavezno autocomplete polje Customer Name.
    public ILocator ProjectCustomerNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Customer Name" })
            .Locator("input");

    // Opciono polje Description.
    public ILocator ProjectDescriptionInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Description" })
            .Locator("textarea");

    // Red projekta u tabeli.
    public ILocator ProjectRow(string projectName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = projectName });

    // Ikonica korpe za konkretan projekat.
    public ILocator DeleteButtonForProject(string projectName) =>
        ProjectRow(projectName)
            .Locator("button:has(i.bi-trash)");

    #endregion

    #region Actions

    // Otvara početnu stranicu Time modula.
    public async Task OpenAsync()
    {
        await TimeMenu.ClickAsync();
    }

    // Otvara Customers stranicu preko Project Info dropdown menija.
    public async Task OpenCustomersAsync()
    {
        await OpenAsync();
        await ProjectInfoMenu.ClickAsync();
        await CustomersLink.ClickAsync();
    }

    // Otvara formu za dodavanje kupca.
    public async Task OpenAddCustomerFormAsync()
    {
        await AddButton.ClickAsync();
    }

    // Pokušava čuvanje prazne forme radi provere validacije.
    public async Task SaveEmptyCustomerFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Popunjava formu i kreira novog kupca.
    public async Task CreateCustomerAsync(
        string customerName,
        string description)
    {
        await CustomerNameInput.FillAsync(customerName);
        await CustomerDescriptionInput.FillAsync(description);
        await SaveButton.ClickAsync();
    }

    // Briše kupca i čeka da njegov red nestane iz tabele.
    public async Task DeleteCustomerAsync(string customerName)
    {
        await DeleteButtonForCustomer(customerName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await CustomerRow(customerName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Projects stranicu.
    public async Task OpenProjectsAsync()
    {
        await OpenAsync();
        await ProjectInfoMenu.ClickAsync();
        await ProjectsLink.ClickAsync();
    }

    // Otvara Add Project formu.
    public async Task OpenAddProjectFormAsync()
    {
        await AddButton.ClickAsync();
    }

    // Pokušava da sačuva praznu Project formu.
    public async Task SaveEmptyProjectFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Kreira projekat i povezuje ga sa postojećim kupcem.
    public async Task CreateProjectAsync(
        string projectName,
        string customerName,
        string description)
    {
        await ProjectNameInput.FillAsync(projectName);

        // Customer Name je autocomplete polje:
        // prvo unosimo tekst, a zatim biramo ponuđenu vrednost.
        await ProjectCustomerNameInput.FillAsync(customerName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = customerName, Exact = true }
        ).ClickAsync();

        await ProjectDescriptionInput.FillAsync(description);
        await SaveButton.ClickAsync();
    }

    // Briše projekat i čeka da njegov red nestane.
    public async Task DeleteProjectAsync(string projectName)
    {
        await DeleteButtonForProject(projectName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await ProjectRow(projectName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    #endregion
}