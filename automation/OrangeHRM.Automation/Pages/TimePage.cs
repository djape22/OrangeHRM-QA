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

    // Ikonica olovke za otvaranje detalja konkretnog projekta.
    public ILocator EditButtonForProject(string projectName) =>
        ProjectRow(projectName)
            .Locator("button:has(i.bi-pencil-fill)");

    // Naslov stranice sa detaljima postojećeg projekta.
    public ILocator EditProjectHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Edit Project", Exact = true }
        );

    // Red određene aktivnosti unutar projekta.
    public ILocator ProjectActivityRow(string activityName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = activityName });

    // Polje za izbor zaposlenog na Employee Timesheets stranici.
    public ILocator TimesheetEmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Prvo View dugme pripada formi Select Employee.
    // First koristimo jer stranica može imati i druga View dugmad.
    public ILocator EmployeeTimesheetViewButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "View", Exact = true }
        ).First;

    // Naslov otvorenog timesheet-a.
    public ILocator EmployeeTimesheetHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Timesheet for", Exact = false }
        );

    // Ukupan broj evidentiranih sati.
    public ILocator TimesheetTotal(string totalHours) =>
        _page.GetByText(
            totalHours,
            new() { Exact = true }
        ).Last;

    // Red audit trail tabele sa određenom akcijom i komentarom.
    public ILocator TimesheetActionRow(
        string action,
        string comment) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = action })
            .Filter(new() { HasText = comment });

    // Polje koje prikazuje trenutno otvoreni period timesheet-a.
    public ILocator TimesheetPeriodInput =>
        _page.Locator("input[placeholder='yyyy-mm-dd']");

    // Leva strelica neposredno pre polja za period.
    // Otvara timesheet prethodne nedelje.
    public ILocator PreviousTimesheetPeriodButton =>
        TimesheetPeriodInput
            .Locator("xpath=preceding::button[1]");

    // Reports dropdown u gornjoj navigaciji Time modula.
    public ILocator ReportsMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Reports" });

    // Project Reports stavka iz Reports menija.
    public ILocator ProjectReportsLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Project Reports", Exact = true }
        );

    // Obavezno autocomplete polje za izbor projekta.
    public ILocator ProjectReportNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Project Name" })
            .Locator("input");

    // View dugme pokreće generisanje izveštaja.
    public ILocator ProjectReportViewButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "View", Exact = true }
        );
    // Pronalazi naziv aktivnosti u Project Report rezultatu.
    // Izveštaj nema semantičku ARIA Row strukturu,
    // zato koristimo tačan vidljivi tekst.
    public ILocator ProjectReportActivity(string activityName) =>
        _page.GetByText(
            activityName,
            new() { Exact = true }
        );

    // Ukupno trajanje prikazano na dnu izveštaja.
    public ILocator ProjectReportTotalDuration(string hours) =>
        _page.GetByText(
            $"Total Duration (Hours): {hours}",
            new() { Exact = true }
        );

    // Attendance dropdown u gornjem meniju Time modula.
    public ILocator AttendanceMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Attendance" });

    // Employee Records stavka unutar Attendance menija.
    public ILocator EmployeeRecordsLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Employee Records", Exact = true }
        );

    // Naslov Employee Attendance Records stranice.
    public ILocator EmployeeAttendanceRecordsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Employee Attendance Records", Exact = true }
        );

    // Obavezno polje Date.
    public ILocator AttendanceDateInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Date" })
            .Locator("input");

    // View dugme na filter formi.
    public ILocator AttendanceViewButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "View", Exact = true }
        ).First;

    // Required poruka vezana isključivo za Attendance Date polje.
    public ILocator AttendanceDateRequiredMessage =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Date" })
            .GetByText(
                "Required",
                new() { Exact = true }
            );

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

    // Otvara detalje projekta preko ikonice olovke.
    public async Task OpenProjectDetailsAsync(string projectName)
    {
        await OpenProjectsAsync();
        await EditButtonForProject(projectName).ClickAsync();
    }

    // Otvara timesheet izabranog zaposlenog.
    public async Task OpenEmployeeTimesheetAsync(
        string employeeName)
    {
        await OpenAsync();

        // Unosimo ime zaposlenog.
        await TimesheetEmployeeNameInput.FillAsync(employeeName);

        // Biramo tačnu vrednost iz autocomplete liste.
        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName, Exact = true }
        ).ClickAsync();

        // Otvaramo timesheet zaposlenog.
        await EmployeeTimesheetViewButton.ClickAsync();
    }

    // Otvara prethodnu nedelju timesheet-a.
    public async Task OpenPreviousTimesheetPeriodAsync()
    {
        await PreviousTimesheetPeriodButton.ClickAsync();
    }

    // Otvara Project Reports i generiše izveštaj za izabrani projekat.
    public async Task OpenProjectReportAsync(string projectName)
    {
        await OpenAsync();

        // Otvaramo Reports dropdown i biramo Project Reports.
        await ReportsMenu.ClickAsync();
        await ProjectReportsLink.ClickAsync();

        // Pretragu pokrećemo samo nazivom projekta.
        await ProjectReportNameInput.FillAsync(projectName);

        // Biramo rezultat koji sadrži naziv projekta.
        // Aplikacija prikazuje Customer Name - Project Name.
        await _page.Locator(".oxd-autocomplete-option")
            .Filter(new() { HasText = projectName })
            .ClickAsync();

        // Generišemo izveštaj.
        await ProjectReportViewButton.ClickAsync();
    }

    // Otvara Employee Attendance Records stranicu.
    public async Task OpenEmployeeAttendanceRecordsAsync()
    {
        await OpenAsync();
        await AttendanceMenu.ClickAsync();
        await EmployeeRecordsLink.ClickAsync();
    }

    // Briše automatski unet datum i pokušava pretragu.
    public async Task ViewAttendanceWithoutDateAsync()
    {
        await AttendanceDateInput.ClickAsync();

        // Eksplicitno označavamo ceo postojeći datum.
        await AttendanceDateInput.PressAsync("Control+A");

        // Brišemo označenu vrednost.
        await AttendanceDateInput.PressAsync("Backspace");

        // Pokušavamo da pokrenemo pregled bez obaveznog datuma.
        await AttendanceViewButton.ClickAsync();
    }

    #endregion

}