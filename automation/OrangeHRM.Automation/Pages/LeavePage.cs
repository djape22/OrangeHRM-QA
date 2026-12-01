using Microsoft.Playwright;
using OrangeHRM.Automation.Configuration;
using System.Text.RegularExpressions;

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

    // Stavka Add Entitlements iz Entitlements menija.
    public ILocator AddEntitlementsLink =>
        _page.Locator(".oxd-topbar-body-nav-tab-link")
            .Filter(new() { HasText = "Add Entitlements" });

    // Naslov forme za dodelu dana odsustva.
    public ILocator AddLeaveEntitlementHeading =>
        _page.GetByText(
            "Add Leave Entitlement",
            new() { Exact = true }
        );

    // Polje za broj dodeljenih dana.
    public ILocator EntitlementDaysInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Entitlement" })
            .Locator("input");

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

    // Link u gornjem meniju koji otvara Assign Leave stranicu.
    public ILocator AssignLeaveLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Assign Leave", Exact = true }
        );

    // Naslov Assign Leave forme.
    public ILocator AssignLeaveHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Assign Leave", Exact = true }
        );

    // Polje za izbor zaposlenog kome dodeljujemo odsustvo.
    public ILocator AssignEmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Padajuća lista za izbor vrste odsustva.
    public ILocator AssignLeaveTypeDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Leave Type" })
            .Locator(".oxd-select-text");

    // Datum početka odsustva.
    // Isti lokator radi i na Assign Leave i Leave List stranici.
    public ILocator FromDateInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "From Date" })
            .Locator("input");

    // Datum završetka odsustva.
    public ILocator ToDateInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "To Date" })
            .Locator("input");

    // Polje za komentar kojim ćemo prepoznati naš testni zahtev.
    public ILocator AssignCommentsInput =>
        _page.Locator("textarea");

    // Dugme koje dodeljuje odsustvo.
    public ILocator AssignButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Assign", Exact = true }
        );

    // Prikaz trenutnog broja raspoloživih dana. istim lokatorom možemo proveriti stanje pre dodeljivanja i posle otkazivanja
    public ILocator LeaveBalance(string days) =>
        _page.GetByText(
            $"{days} Day(s)",
            new() { Exact = true }
        );

    // Polje zaposlenog na Leave List stranici.
    public ILocator LeaveListEmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Padajuća lista za izbor statusa zahteva.
    public ILocator LeaveStatusDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Show Leave with Status" })
            .Locator(".oxd-select-text");

    // Search dugme na Leave List stranici.
    public ILocator LeaveListSearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    // Pronalazi zahtev preko jedinstvenog komentara testa.Zahtev pronalazimo preko komentara koji će biti jedinstven npr.QA automated leave A82F31C4
    //To je pouzdanije nego traženje samo preko zaposlenog i datuma, jer na istom datumu može postojati više zapisa.
    public ILocator LeaveRequestRow(string comment) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = comment });

    // Dugme sa tri tačke u redu pronađenog zahteva.
    public ILocator ActionsButtonForLeave(string comment) =>
        LeaveRequestRow(comment)
            .Locator("button:has(i.bi-three-dots-vertical)");

    // Opcija u meniju koji se otvara klikom na tri tačke.
    // Nije klasično HTML dugme, zato je pronalazimo preko teksta.
    public ILocator CancelLeaveButton =>
        _page.GetByText(
            "Cancel Leave",
            new() { Exact = true }
        );
    public ILocator SuccessfullyUpdatedMessage =>
        _page.GetByText(
            "Successfully Updated",
            new() { Exact = true }
        );

    // Pronalazi poruku Required unutar određenog polja forme.
    public ILocator RequiredMessageFor(string fieldLabel) =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = fieldLabel })
            .GetByText(
                "Required",
                new() { Exact = true }
            );

    // Poruka kada je završni datum pre početnog datuma.
    public ILocator InvalidDateRangeMessage =>
        _page.GetByText(
            "To date should be after from date",
            new() { Exact = true }
        );

    // Apply opcija preko koje ESS zaposleni podnosi zahtev.
    public ILocator ApplyLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Apply", Exact = true }
        );

    // Naslov forme za podnošenje zahteva.
    public ILocator ApplyLeaveHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Apply Leave", Exact = true }
        );

    // Vrsta odsustva koju ESS zaposleni želi da koristi.
    public ILocator ApplyLeaveTypeDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Leave Type" })
            .Locator(".oxd-select-text");

    // Komentar kojim ćemo kasnije pronaći zahtev.
    public ILocator ApplyCommentsInput =>
        _page.Locator("textarea");

    // Dugme kojim ESS korisnik podnosi zahtev.
    public ILocator ApplyButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Apply", Exact = true }
        );

    // My Leave prikazuje zahteve trenutno prijavljenog ESS korisnika.
    public ILocator MyLeaveLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "My Leave", Exact = true }
        );

    public ILocator MyLeaveHeading =>
     _page.GetByRole(
         AriaRole.Heading,
         new() { Name = "My Leave List", Exact = true }
     );

    // Approve dugme samo u redu koji sadrži jedinstveni komentar testa.
    public ILocator ApproveButtonForLeave(string comment) =>
        LeaveRequestRow(comment)
            .GetByRole(
                AriaRole.Button,
                new() { Name = "Approve", Exact = true }
            );

    // Duration se pojavljuje kada su From Date i To Date isti.
    public ILocator DurationDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Duration" })
            .Locator(".oxd-select-text");

    // Direktno Cancel dugme u My Leave redu.
    // ESS korisnik njime otkazuje sopstveni zahtev.
    public ILocator CancelOwnLeaveButton(string comment) =>
        LeaveRequestRow(comment)
            .GetByRole(
                AriaRole.Button,
                new() { Name = "Cancel", Exact = true }
            );

    // Holidays opcija unutar Configure menija.
    public ILocator HolidaysLink =>
        _page.Locator(".oxd-topbar-body-nav-tab-link")
            .Filter(new() { HasText = "Holidays" });

    // Naslov Holidays liste.
    public ILocator HolidaysHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Holidays", Exact = true }
        );

    // Naslov forme za dodavanje praznika.
    public ILocator AddHolidayHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Holiday", Exact = true }
        );

    // Naziv novog praznika.
    public ILocator HolidayNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    // Datum praznika.
    public ILocator HolidayDateInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Date" })
            .Locator("input");

    // Full Day ili Half Day.
    // Dovoljan je stabilni deo naziva jer prikaz sadrži
    // razmak u tekstu "Full Day/ Half Day".
    public ILocator HolidayDurationDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Full Day" })
            .Locator(".oxd-select-text");

    // Red praznika pronađen preko jedinstvenog naziva.
    public ILocator HolidayRow(string holidayName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = holidayName });

    // Korpa za brisanje pronađenog praznika.
    public ILocator DeleteButtonForHoliday(string holidayName) =>
        HolidayRow(holidayName)
            .Locator("button:has(i.bi-trash)");

    // Reports meni u gornjoj navigaciji.
    public ILocator ReportsMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Reports" });

    // Exact razlikuje administratorski izveštaj
    // od opcije "My Leave Entitlements and Usage Report".
    public ILocator LeaveEntitlementsReportLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new()
            {
                Name = "Leave Entitlements and Usage Report",
                Exact = true
            }
        );

    // Naslov učitane Report forme.
    public ILocator LeaveEntitlementsReportHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Leave Entitlements and Usage Report",
                Exact = true
            }
        );

    // Generate dugme potvrđuje da je glavna funkcija forme učitana.
    public ILocator GenerateReportButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Generate", Exact = true }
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
        await LeaveMenu.ClickAsync();

        await ConfigureMenu.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ConfigureMenu.ClickAsync();
        await LeaveTypesLink.ClickAsync();

        await LeaveTypesHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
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

    // Otvara formu za dodavanje Leave Entitlement-a.
    public async Task OpenAddEntitlementsAsync()
    {
        await LeaveMenu.ClickAsync();

        await EntitlementsMenu.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await EntitlementsMenu.ClickAsync();
        await AddEntitlementsLink.ClickAsync();

        await AddLeaveEntitlementHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Dodeljuje dane odsustva izabranom zaposlenom.
    public async Task CreateEntitlementAsync(
        string employeeName,
        string leaveType,
        string days,
        int? year = null)
    {
        await EntitlementEmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName }
        ).ClickAsync();

        await EntitlementLeaveTypeDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = leaveType, Exact = true }
        ).ClickAsync();

        if (year.HasValue) await SelectEntitlementYearAsync(year.Value);
        await EntitlementDaysInput.FillAsync(days);
        await SaveButton.ClickAsync();

        var confirmationDialog =
            _page.Locator("div[role='dialog']:visible")
                .Filter(new() { HasText = "Updating Entitlement" });

        try
        {
            await confirmationDialog.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 3000
                }
            );

            await confirmationDialog.GetByRole(
                AriaRole.Button,
                new() { Name = "Confirm", Exact = true }
            ).ClickAsync();

            await confirmationDialog.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 10000
                }
            );
        }
        catch (TimeoutException)
        {
            // Novi entitlement ne prikazuje prozor za potvrdu.
        }
    }

    // Otvara Entitlements meni i bira Employee Entitlements.
    public async Task OpenEmployeeEntitlementsAsync()
    {
        await LeaveMenu.ClickAsync();

        await EntitlementsMenu.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await EntitlementsMenu.ClickAsync();
        await EmployeeEntitlementsLink.ClickAsync();

        await LeaveEntitlementsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pretražuje entitlement određenog zaposlenog i Leave Type-a.
    public async Task SearchEmployeeEntitlementsAsync(
        string employeeName,
        string leaveType,
        int? year = null)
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

        if (year.HasValue) await SelectEntitlementYearAsync(year.Value);
        // Pokrećemo pretragu.
        var response = await _page.RunAndWaitForResponseAsync(
            () => EntitlementSearchButton.ClickAsync(),
            response => response.Request.Method == "GET" &&
                new Uri(response.Url).AbsolutePath.EndsWith("/leave/leave-entitlements"));
        if (!response.Ok)
            throw new InvalidOperationException($"Pretraga entitlement-a nije uspela: HTTP {response.Status}.");
        await response.FinishedAsync();
        await Microsoft.Playwright.Assertions.Expect(
            _page.Locator(".oxd-loading-spinner:visible")).ToHaveCountAsync(0);
    }

    // Godišnji period January 01 - December 31, koji priprema provisioning.
    private async Task SelectEntitlementYearAsync(int year)
    {
        await _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Leave Period" })
            .Locator(".oxd-select-text").ClickAsync();
        await _page.GetByRole(AriaRole.Option,
            new() { NameRegex = new Regex($@"\b{year}\b") }).ClickAsync();
    }

    // Otvara Assign Leave formu iz gornjeg menija.
    public async Task OpenAssignLeaveAsync()
    {
        await AssignLeaveLink.ClickAsync();
    }

    // Popunjava formu i dodeljuje jedan ceo dan odsustva.
    public async Task AssignLeaveAsync(
        string employeeName,
        string leaveType,
        string leaveDate,
        string comment)
    {
        // Biramo zaposlenog iz autocomplete liste.
        await AssignEmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName, Exact = true }
        ).ClickAsync();

        // Biramo vrstu odsustva.
        await AssignLeaveTypeDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = leaveType, Exact = true }
        ).ClickAsync();

        // OrangeHRM automatski može da popuni To Date,
        // zato oba datuma unosimo metodom koja prvo briše staru vrednost.
        await ReplaceDateAsync(FromDateInput, leaveDate);
        await ReplaceDateAsync(ToDateInput, leaveDate);

        // Jedinstveni komentar koristimo za pronalaženje zahteva.
        await AssignCommentsInput.FillAsync(comment);

        await AssignButton.ClickAsync();
    }

    // Pretražuje Leave List po datumu, zaposlenom i statusu.
    public async Task SearchLeaveRequestAsync(
        string leaveDate,
        string employeeName,
        string status)
    {
        // OrangeHRM automatski može da popuni To Date,
        // zato oba datuma unosimo metodom koja prvo briše staru vrednost.
        await ReplaceDateAsync(FromDateInput, leaveDate);
        await ReplaceDateAsync(ToDateInput, leaveDate);

        // Biramo zaposlenog iz ponuđene autocomplete liste.
        await LeaveListEmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName, Exact = true }
        ).ClickAsync();

        // Dodajemo Scheduled ili Cancelled status u filter.
        await LeaveStatusDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = status, Exact = true }
        ).ClickAsync();

        await LeaveListSearchButton.ClickAsync();
    }

    // Otvara meni sa tri tačke i otkazuje pronađeno odsustvo.
    public async Task CancelLeaveAsync(string comment)
    {
        await ActionsButtonForLeave(comment).ClickAsync();
        await CancelLeaveButton.ClickAsync();
    }

    // Potpuno briše postojeći datum pre unosa nove vrednosti.
    // Backspace je potreban jer OrangeHRM date komponenta
    // ne reaguje pouzdano samo na Control+A.
    private static async Task ReplaceDateAsync(
        ILocator dateInput,
        string date)
    {
        await dateInput.ClickAsync();

        // Označavamo i eksplicitno brišemo postojeću vrednost.
        await dateInput.PressAsync("Control+A"); //Control+A označi postojeći datum.
        await dateInput.PressAsync("Backspace"); //Backspace ga zaista obriše.

        // Unosimo novi datum u prazno polje.
        await dateInput.FillAsync(date);

        // Tab aktivira OrangeHRM validaciju datuma.
        await dateInput.PressAsync("Tab");
    }

    // Klikće Assign bez popunjavanja forme.
    // Koristi se za proveru obaveznih polja.
    public async Task SubmitEmptyAssignLeaveAsync()
    {
        await AssignButton.ClickAsync();
    }

    // Unosi različite početne i završne datume.
    // Koristi se za proveru validacije redosleda datuma.
    public async Task EnterAssignLeaveDatesAsync(
        string fromDate,
        string toDate)
    {
        await ReplaceDateAsync(FromDateInput, fromDate);
        await ReplaceDateAsync(ToDateInput, toDate);
    }

    // Otvara Apply formu za trenutno prijavljenog ESS korisnika.
    public async Task OpenApplyLeaveAsync()
    {
        await LeaveMenu.ClickAsync();
        await ApplyLink.ClickAsync();
    }

    // Bira Leave Type bez podnošenja zahteva.
    // Koristi se i za proveru vraćenog broja dana.
    public async Task SelectApplyLeaveTypeAsync(string leaveType)
    {
        await ApplyLeaveTypeDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = leaveType, Exact = true }
        ).ClickAsync();
    }

    // ESS korisnik bira vrstu odsustva, datum i podnosi zahtev.
    public async Task ApplyForLeaveAsync(
        string leaveType,
        string leaveDate,
        string comment)
    {
        await SelectApplyLeaveTypeAsync(leaveType);

        // Brišemo automatske vrednosti pre unosa testnog datuma.
        await ReplaceDateAsync(FromDateInput, leaveDate);
        await ReplaceDateAsync(ToDateInput, leaveDate);

        // Jedinstveni komentar omogućava pronalaženje baš ovog zahteva.
        await ApplyCommentsInput.FillAsync(comment);

        await ApplyButton.ClickAsync();
    }

    // Otvara zahteve trenutno prijavljenog ESS korisnika.
    public async Task OpenMyLeaveAsync()
    {
        await MyLeaveLink.ClickAsync();
        // Podrazumevani filter tekuće godine skriva januarski zahtev u decembru.
        await ReplaceDateAsync(FromDateInput, TestSettings.Calendar.LeaveFilterFrom);
        await ReplaceDateAsync(ToDateInput, TestSettings.Calendar.LeaveFilterTo);
        await LeaveListSearchButton.ClickAsync();
    }

    // Administrator odobrava zahtev pronađen preko jedinstvenog komentara.
    public async Task ApproveLeaveAsync(string comment)
    {
        await ApproveButtonForLeave(comment).ClickAsync();
    }

    // ESS korisnik podnosi zahtev za pola radnog dana.
    public async Task ApplyForHalfDayLeaveAsync(
        string leaveType,
        string leaveDate,
        string duration,
        string comment)
    {
        // Biramo vrstu odsustva.
        await SelectApplyLeaveTypeAsync(leaveType);

        // Isti početni i završni datum aktiviraju polje Duration.
        await ReplaceDateAsync(FromDateInput, leaveDate);
        await ReplaceDateAsync(ToDateInput, leaveDate);

        // Biramo jutarnju ili popodnevnu polovinu dana.
        await DurationDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = duration, Exact = true }
        ).ClickAsync();

        // Jedinstveni komentar omogućava pronalaženje zahteva.
        await ApplyCommentsInput.FillAsync(comment);

        await ApplyButton.ClickAsync();
    }

    // ESS korisnik otkazuje sopstveni zahtev iz My Leave liste.
    public async Task CancelOwnLeaveAsync(string comment)
    {
        await CancelOwnLeaveButton(comment).ClickAsync();
    }

    // Otvara Holidays listu preko Configure menija.
    public async Task OpenHolidaysAsync()
    {
        await ConfigureMenu.ClickAsync();
        await HolidaysLink.ClickAsync();
    }

    // Otvara Add Holiday formu.
    public async Task OpenAddHolidayFormAsync()
    {
        await AddButton.ClickAsync();
    }

    // Kreira celodnevni ili poludnevni praznik.
    public async Task CreateHolidayAsync(
        string holidayName,
        string holidayDate,
        string duration)
    {
        await HolidayNameInput.FillAsync(holidayName);

        // Pouzdano brišemo eventualnu staru vrednost datuma.
        await ReplaceDateAsync(
            HolidayDateInput,
            holidayDate
        );

        await HolidayDurationDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = duration, Exact = true }
        ).ClickAsync();

        await SaveButton.ClickAsync();

        var confirmButton =
    _page.GetByRole(
        AriaRole.Button,
        new() { Name = "Confirm", Exact = true }
    );

        try
        {
            await confirmButton.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 3000
                }
            );

            await confirmButton.ClickAsync();
        }
        catch (TimeoutException)
        {
            // Ako entitlement nije ranije postojao, potvrda se ne prikazuje.
        }
    }

    // Briše praznik i čeka da nestane iz liste.
    public async Task DeleteHolidayAsync(string holidayName)
    {
        await DeleteButtonForHoliday(holidayName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await HolidayRow(holidayName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Leave Entitlements and Usage Report.
    public async Task OpenLeaveEntitlementsReportAsync()
    {
        await ReportsMenu.ClickAsync();
        await LeaveEntitlementsReportLink.ClickAsync();
    }
    #endregion
}