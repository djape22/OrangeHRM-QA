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
    #endregion
}