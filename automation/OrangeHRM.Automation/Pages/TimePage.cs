using Microsoft.Playwright;
using OrangeHRM.Automation.Configuration;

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

    // Otvoren modalni prozor za dodavanje aktivnosti.
    public ILocator AddActivityDialog =>
        _page.Locator("div[role='dialog']:visible");

    // Naslov modala za dodavanje aktivnosti.
    public ILocator AddActivityHeading =>
    AddActivityDialog.GetByText(
        "Add Project Activity",
        new() { Exact = true }
    );

    // Polje Name unutar modala.
    public ILocator ActivityNameInput =>
        AddActivityDialog.Locator("input");

    // Save dugme samo unutar modala.
    public ILocator ActivitySaveButton =>
        AddActivityDialog.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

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

    // Kreira prazan timesheet za trenutno otvoreni period.
    public ILocator CreateTimesheetButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Create Timesheet", Exact = true }
        );

    // Otvara uređivanje postojećeg timesheet-a.
    public ILocator EditTimesheetButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Edit", Exact = true }
        );

    // Naslov forme za uređivanje timesheet-a.
    public ILocator EditTimesheetHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Edit Timesheet for", Exact = false }
        );

    // Autocomplete polje za izbor projekta.
    public ILocator TimesheetProjectInput =>
        _page.GetByPlaceholder("Type for hints...");

    // Padajuća lista za izbor aktivnosti.
    public ILocator TimesheetActivityDropdown =>
        _page.Locator(".oxd-select-text").First;

    // Sedam polja za unos sati, od ponedeljka do nedelje.
    public ILocator TimesheetHoursInputs =>
    _page.Locator("input:not([placeholder]):visible");

    // Čuva unete sate.
    public ILocator TimesheetSaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Šalje timesheet administratoru na odobravanje.
    public ILocator TimesheetSubmitButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Submit", Exact = true }
        );

    // Administrator odobrava poslati timesheet.
    public ILocator TimesheetApproveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Approve", Exact = true }
        );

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

    // Employee Reports stavka iz Reports dropdown menija.
    public ILocator EmployeeReportsLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Employee Reports", Exact = true }
        );

    // Naslov Employee Report stranice.
    public ILocator EmployeeReportHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Employee Report", Exact = true }
        );

    // Obavezno autocomplete polje Employee Name.
    public ILocator EmployeeReportEmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Prekidač Only Include Approved Timesheets.
    public ILocator ApprovedTimesheetsOnlyCheckbox =>
        _page.GetByRole(AriaRole.Checkbox);

    // Vidljivi deo OrangeHRM switch kontrole.
    // Njega klikćemo jer prekriva originalni checkbox.
    public ILocator ApprovedTimesheetsOnlySwitch =>
        _page.Locator("span.oxd-switch-input").First;

    // View dugme na Employee Report formi.
    public ILocator EmployeeReportViewButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "View", Exact = true }
        );

    // Rezultat sadrži naziv kupca i projekta,
    // zato koristimo deo teksta umesto Exact = true.
    public ILocator EmployeeReportProject(string projectName) =>
        _page.GetByText(
            projectName,
            new() { Exact = false }
        );

    // Aktivnost prikazana u rezultatu izveštaja.
    public ILocator EmployeeReportActivity(string activityName) =>
        _page.GetByText(
            activityName,
            new() { Exact = true }
        );

    // Ukupno trajanje prikazano u Employee Report rezultatu.
    public ILocator EmployeeReportTotalDuration(string hours) =>
        _page.GetByText(
            $"Total Duration (Hours): {hours}",
            new() { Exact = true }
        );

    // Stavka Attendance Summary u Reports padajućem meniju.
    public ILocator AttendanceSummaryLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Attendance Summary", Exact = true }
        );

    // Naslov otvorenog izveštaja.
    public ILocator AttendanceSummaryHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Attendance Total Summary Report",
                Exact = true
            }
        );

    // Employee Name autocomplete polje.
    public ILocator AttendanceSummaryEmployeeInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // From datum.
    public ILocator AttendanceSummaryFromDateInput =>
        _page.GetByPlaceholder("From", new() { Exact = true });

    // To datum.
    public ILocator AttendanceSummaryToDateInput =>
        _page.GetByPlaceholder("To", new() { Exact = true });

    // Rezultat ukupnog vremena.
    public ILocator AttendanceSummaryHours(string hours) =>
        _page.GetByText(hours, new() { Exact = true });

    // Punch In/Out stavka padajućeg menija.
    public ILocator PunchInOutLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Punch In/Out", Exact = true }
        );

    // Naslov forme kada korisnik nije započeo smenu.
    public ILocator PunchInHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Punch In", Exact = true }
        );

    // Naslov forme kada korisnik ima otvorenu smenu.
    public ILocator PunchOutHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Punch Out", Exact = true }
        );

    // Opciono polje za napomenu.
    public ILocator PunchNoteInput =>
        _page.Locator("textarea");

    // Dugme za početak smene.
    public ILocator PunchInButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "In", Exact = true }
        );

    // Dugme za završetak smene.
    public ILocator PunchOutButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Out", Exact = true }
        );

    // Configuration stavka u Attendance padajućem meniju.
    public ILocator AttendanceConfigurationLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Configuration", Exact = true }
        );

    // Naslov stranice.
    public ILocator AttendanceConfigurationHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Attendance Configuration", Exact = true }
        );

    // Prva dozvola: zaposleni može promeniti trenutno vreme.
    public ILocator ChangeCurrentTimeOption =>
        _page.GetByText(
            "Employee can change current time when punching in/out",
            new() { Exact = true }
        );

    // Druga dozvola: zaposleni može menjati i brisati svoje zapise.
    public ILocator EditOwnAttendanceOption =>
        _page.GetByText(
            "Employee can edit/delete own attendance records",
            new() { Exact = true }
        );

    // Treća dozvola: supervizor upravlja zapisima podređenih.
    public ILocator ManageSubordinateAttendanceOption =>
        _page.GetByText(
            "Supervisor can add/edit/delete attendance records of subordinates",
            new() { Exact = true }
        );

    // Tri prava podešena su preko pravih HTML checkbox elemenata.
    public ILocator AttendanceConfigurationCheckboxes =>
        _page.GetByRole(AriaRole.Checkbox);

    // Prikazuje trenutno stanje otvorenog timesheeta.
    public ILocator TimesheetStatus(string status) =>
        _page.GetByText(
            $"Status: {status}",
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

    // Kreira novu aktivnost unutar postojećeg projekta.
    public async Task CreateProjectActivityAsync(
        string projectName,
        string activityName)
    {
        await OpenProjectDetailsAsync(projectName);

        await EditProjectHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await AddButton.Last.ClickAsync();

        await AddActivityHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ActivityNameInput.FillAsync(activityName);
        await ActivitySaveButton.ClickAsync();

        await AddActivityDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        await ProjectActivityRow(activityName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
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

    // Kreira i popunjava radnu nedelju sa ukupno 40 sati.
    public async Task CreateWeeklyTimesheetAsync(
        string projectName,
        string activityName)
    {
        // Na praznoj nedelji prvo kreiramo timesheet.
        if (await CreateTimesheetButton.IsVisibleAsync())
        {
            await CreateTimesheetButton.ClickAsync();
        }

        await EditTimesheetButton.ClickAsync();

        await EditTimesheetHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        // Biramo projekat iz autocomplete liste.
        await TimesheetProjectInput.FillAsync(projectName);

        await _page.Locator(".oxd-autocomplete-option")
            .Filter(new() { HasText = projectName })
            .First
            .ClickAsync();

        // Biramo aktivnost projekta.
        await TimesheetActivityDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = activityName, Exact = true }
        ).ClickAsync();

        // Unosimo po osam sati od ponedeljka do petka.
        for (var day = 0; day < 5; day++)
        {
            await TimesheetHoursInputs.Nth(day).FillAsync("8");
        }

        await TimesheetSaveButton.ClickAsync();

        // Potvrđujemo da je sačuvano ukupno 40 sati.
        await TimesheetTotal("40:00").WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Šalje popunjeni timesheet i zatim ga odobrava.
    public async Task SubmitAndApproveTimesheetAsync()
    {
        await TimesheetSubmitButton.ClickAsync();

        await TimesheetApproveButton.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await TimesheetApproveButton.ClickAsync();

        await TimesheetStatus("Approved").WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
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

        // Ne sabiramo stare nedelje iz trajnog lokalnog volumena.
        await SetReportPeriodAsync();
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

    // Otvara Employee Report i prikazuje samo odobrene timesheet sate.
    public async Task OpenApprovedEmployeeReportAsync(
        string employeeName)
    {
        await OpenAsync();

        // Otvaramo Reports meni i biramo Employee Reports.
        await ReportsMenu.ClickAsync();
        await EmployeeReportsLink.ClickAsync();

        // Biramo zaposlenog iz autocomplete liste.
        await EmployeeReportEmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName, Exact = true }
        ).ClickAsync();

        // Checkbox čitamo radi provere stanja,
        // ali klik izvršavamo na vidljivom switch elementu.
        if (!await ApprovedTimesheetsOnlyCheckbox.IsCheckedAsync())
        {
            await ApprovedTimesheetsOnlySwitch.ClickAsync();
        }

        await SetReportPeriodAsync();
        await EmployeeReportViewButton.ClickAsync();
    }

    private async Task SetReportPeriodAsync()
    {
        var dates = _page.Locator(".oxd-date-input input");
        await ReplaceReportDateAsync(dates.Nth(0), TestCalendar.Iso(TestSettings.Calendar.TimesheetStart));
        await ReplaceReportDateAsync(dates.Nth(1), TestCalendar.Iso(TestSettings.Calendar.TimesheetEnd));
    }

    private static async Task ReplaceReportDateAsync(ILocator input, string value)
    {
        await input.ClickAsync();
        await input.PressAsync("Control+A");
        await input.PressAsync("Backspace");
        await input.FillAsync(value);
        await input.PressAsync("Tab");
    }

    // Otvara Attendance Summary, postavlja zaposlenog i period,
    // a zatim generiše izveštaj.
    public async Task OpenAttendanceSummaryAsync(
        string employeeName,
        string fromDate,
        string toDate)
    {
        await OpenAsync();
        await ReportsMenu.ClickAsync();
        await AttendanceSummaryLink.ClickAsync();

        // Employee Name je autocomplete polje.
        await AttendanceSummaryEmployeeInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName, Exact = true }
        ).ClickAsync();

        // FillAsync zamenjuje postojeću vrednost datumom testa.
        await AttendanceSummaryFromDateInput.FillAsync(fromDate);
        await AttendanceSummaryToDateInput.FillAsync(toDate);

        await EmployeeReportViewButton.ClickAsync();
    }

    // Otvara Punch In/Out stranicu.
    public async Task OpenPunchInOutAsync()
    {
        await OpenAsync();
        await AttendanceMenu.ClickAsync();
        await PunchInOutLink.ClickAsync();
    }

    // Započinje radnu evidenciju sa napomenom.
    public async Task PunchInAsync(string note)
    {
        await PunchNoteInput.FillAsync(note);
        await PunchInButton.ClickAsync();
    }

    // Završava radnu evidenciju sa cleanup napomenom.
    public async Task PunchOutAsync(string note)
    {
        await PunchNoteInput.FillAsync(note);
        await PunchOutButton.ClickAsync();
    }

    // Otvara Attendance Configuration bez menjanja podešavanja.
    public async Task OpenAttendanceConfigurationAsync()
    {
        await OpenAsync();
        await AttendanceMenu.ClickAsync();
        await AttendanceConfigurationLink.ClickAsync();
    }

    // Vraća se kroz prethodne nedelje dok ne pronađe
    // period u kojem se nalazi naš stalni testni timesheet.
    public async Task OpenTimesheetPeriodAsync(
        string expectedPeriod,
        int maximumAttempts = 20)
    {
        for (var attempt = 0;
             attempt <= maximumAttempts;
             attempt++)
        {
            var currentPeriod =
                await TimesheetPeriodInput.InputValueAsync();

            // Traženi period je pronađen.
            if (currentPeriod == expectedPeriod)
            {
                return;
            }

            if (attempt == maximumAttempts) break;
            // Otvaramo prethodnu nedelju.
            await OpenPreviousTimesheetPeriodAsync();

            var periodChanged = false;

            // Čekamo da OrangeHRM zaista završi promenu perioda
            // pre nego što dozvolimo sledeći klik.
            for (var waitAttempt = 0;
                 waitAttempt < 100;
                 waitAttempt++)
            {
                var newPeriod =
                    await TimesheetPeriodInput.InputValueAsync();

                if (newPeriod != currentPeriod)
                {
                    periodChanged = true;
                    break;
                }

                await _page.WaitForTimeoutAsync(100);
            }

            if (!periodChanged)
            {
                throw new TimeoutException(
                    "Timesheet period se nije promenio nakon klika."
                );
            }

            await _page.WaitForLoadStateAsync(
                   LoadState.NetworkIdle
            );
        }

        throw new InvalidOperationException(
            $"Timesheet period nije pronađen: {expectedPeriod}"
        );
    }

    #endregion

}