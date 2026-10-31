using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Claim modul.
/// </summary>
public class ClaimPage
{
    private readonly IPage _page;

    public ClaimPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Claim stavka u levom glavnom meniju.
    public ILocator ClaimMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Claim", Exact = true }
        );

    // Naslov početne Employee Claims stranice.
    public ILocator EmployeeClaimsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Employee Claims", Exact = true }
        );

    // Configuration dropdown u gornjoj navigaciji.
    public ILocator ConfigurationMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Configuration" });

    // Events opcija iz Configuration dropdown menija.
    public ILocator EventsLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Events", Exact = true }
        );

    // Naslov Events stranice.
    public ILocator EventsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Events", Exact = true }
        );

    // Dugme vizuelno sadrži ikonicu plus i tekst Add,
    // zato ne koristimo potpuno podudaranje imena.
    public ILocator AddButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }
        );

    // Naslov forme za dodavanje događaja.
    public ILocator AddEventHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Add Event",
                Exact = true
            }
        );

    // Obavezno polje Event Name.
    public ILocator EventNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Event Name" })
            .Locator("input");

    // Opciono Description polje.
    public ILocator EventDescriptionInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Description" })
            .Locator("textarea");

    // Active switch koristi skriveni HTML checkbox.
    public ILocator ActiveCheckbox =>
        _page.GetByRole(AriaRole.Checkbox);

    // Save dugme na Add Event formi.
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


    // Toast poruka nakon uspešnog čuvanja.
    public ILocator SuccessfullySavedMessage =>
        _page.GetByText(
            "Successfully Saved",
            new() { Exact = true }
        );

    // Toast poruka nakon uspešnog brisanja.
    public ILocator SuccessfullyDeletedMessage =>
        _page.GetByText(
            "Successfully Deleted",
            new() { Exact = true }
        );

    // Pronalazi red tabele koji sadrži određeni Event.
    public ILocator EventRow(string eventName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = eventName });

    // Ikonica korpe u redu konkretnog Event-a.
    public ILocator DeleteButtonForEvent(string eventName) =>
        EventRow(eventName)
            .Locator("button:has(i.bi-trash)");

    // Modalni prozor za potvrdu brisanja Event-a.
    public ILocator ConfirmationDialog =>
    _page.Locator(
        "div[role='dialog']:not(.oxd-overlay--hide)"
    );

    // Crveno dugme za potvrdu trajnog brisanja
    // unutar otvorenog confirmation modala.
    public ILocator ConfirmDeleteButton =>
        ConfirmationDialog
            .Locator("button.oxd-button--label-danger");

    // Expense Types opcija iz Configuration menija.
    public ILocator ExpenseTypesLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Expense Types", Exact = true }
        );

    // Naslov Expense Types stranice.
    public ILocator ExpenseTypesHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Expense Types", Exact = true }
        );

    // Naslov forme za dodavanje tipa troška.
    public ILocator AddExpenseTypeHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Expense Type", Exact = true }
        );

    // Obavezno polje Name.
    public ILocator ExpenseTypeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    // Opciono polje Description.
    public ILocator ExpenseTypeDescriptionInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Description" })
            .Locator("textarea");

    // Active prekidač u Expense Type formi.
    public ILocator ExpenseTypeActiveCheckbox =>
        _page.GetByRole(AriaRole.Checkbox);

    // Red tabele koji sadrži određeni Expense Type.
    public ILocator ExpenseTypeRow(string expenseTypeName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = expenseTypeName });

    // Delete dugme konkretnog Expense Type zapisa.
    public ILocator DeleteButtonForExpenseType(
        string expenseTypeName) =>
        ExpenseTypeRow(expenseTypeName)
            .Locator("button:has(i.bi-trash)");

    // Submit Claim opcija u gornjoj navigaciji.
    public ILocator SubmitClaimLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Submit Claim", Exact = true }
        );

    // Naslov forme za kreiranje Claim zahteva.
    public ILocator CreateClaimRequestHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Create Claim Request", Exact = true }
        );

    // Event dropdown.
    public ILocator ClaimEventDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Event" })
            .Locator(".oxd-select-text");

    // Currency dropdown.
    public ILocator ClaimCurrencyDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Currency" })
            .Locator(".oxd-select-text");

    // Opciono Remarks polje.
    public ILocator ClaimRemarksInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Remarks" })
            .Locator("textarea");

    // Dugme Create na Claim formi.
    public ILocator CreateClaimButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Create", Exact = true }
        );

    // Naslov detalja kreiranog Claim zahteva.
    public ILocator SubmitClaimHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Submit Claim", Exact = true }
        );

    // Cancel dugme na stranici detalja zahteva.
    public ILocator CancelClaimButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Cancel", Exact = true }
        );

    // Dugme za potvrdu otkazivanja zahteva,
    // ako OrangeHRM prikaže confirmation modal.
    public ILocator ConfirmCancelClaimButton =>
    ConfirmationDialog
        .Locator("button.oxd-button--label-danger");

    // My Claims opcija u gornjoj navigaciji.
    public ILocator MyClaimsLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "My Claims", Exact = true }
        );

    // Naslov My Claims stranice.
    public ILocator MyClaimsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "My Claims", Exact = true }
        );

    // Red konkretnog Claim zahteva.
    // Jedinstveni Remarks tekst prikazuje se kao Description.
    public ILocator ClaimRequestRow(string remarks) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = remarks });

    // Status Claim zahteva prikazan je kao disabled input polje.
    public ILocator ClaimStatusInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Status" })
            .Locator("input");

    // Assign Claim opcija u gornjoj navigaciji.
    public ILocator AssignClaimLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Assign Claim", Exact = true }
        );

    // Employee Name autocomplete polje na Assign Claim formi.
    public ILocator AssignClaimEmployeeInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Naslov detalja dodeljenog Claim zahteva.
    public ILocator AssignClaimHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Assign Claim", Exact = true }
        );

    // Prvo Add dugme pripada Expenses odeljku.
    // Drugo Add dugme pripada Attachments odeljku.
    // Naslov Expenses odeljka.
    public ILocator ExpensesHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Expenses", Exact = true }
        );

    // Prvo Add dugme koje se nalazi posle Expenses naslova.
    public ILocator AddExpenseButton =>
        ExpensesHeading.Locator(
            "xpath=following::button[contains(normalize-space(.),'Add')][1]"
        );

    // Samo trenutno aktivan i vidljiv Add Expense modal.
    public ILocator AddExpenseDialog =>
        _page.Locator(
            "div[role='dialog']:not(.oxd-overlay--hide)"
        );

    // Vizuelni naslov modala nije nužno semantički heading.
    public ILocator AddExpenseHeading =>
        AddExpenseDialog.GetByText(
            "Add Expense",
            new() { Exact = true }
        );

    // Expense Type dropdown unutar Add Expense forme.
    public ILocator ExpenseDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Expense Type" })
            .Locator(".oxd-select-text");

    // Datum troška.
    public ILocator ExpenseDateInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Date" })
            .Locator("input");

    // Iznos troška.
    public ILocator ExpenseAmountInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Amount" })
            .Locator("input");

    // Napomena troška.
    public ILocator ExpenseNoteInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Note" })
            .Locator("textarea");

    // Ukupan iznos prikazan na Claim detaljima.
    public ILocator ClaimTotalAmount(
        string currency,
        string amount) =>
        _page.GetByText(
            $"Total Amount ({currency}) : {amount}",
            new() { Exact = true }
        );

    // Završno Submit dugme na Claim detaljima.
    public ILocator SubmitClaimButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Submit", Exact = true }
        );

    #endregion

    #region Actions

    // Otvara početnu stranicu Claim modula.
    public async Task OpenAsync()
    {
        await ClaimMenu.ClickAsync();

        await EmployeeClaimsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Events stranicu preko Configuration menija.
    public async Task OpenEventsAsync()
    {
        await ConfigurationMenu.ClickAsync();
        await EventsLink.ClickAsync();

        await EventsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Add Event formu.
    public async Task OpenAddEventFormAsync()
    {
        await AddButton.ClickAsync();

        await AddEventHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava da sačuva praznu Event formu
    // radi provere obaveznog polja.
    public async Task SaveEmptyEventFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Kreira novi Claim Event.
    public async Task CreateEventAsync(
        string eventName,
        string description,
        bool active)
    {
        await EventNameInput.FillAsync(eventName);
        await EventDescriptionInput.FillAsync(description);

        var currentState =
            await ActiveCheckbox.IsCheckedAsync();

        // Switch menjamo samo ako njegovo trenutno stanje
        // nije jednako stanju koje test zahteva.
        if (currentState != active)
        {
            await ActiveCheckbox
                .Locator(
                    "xpath=following-sibling::span[contains(@class,'oxd-switch-input')]"
                )
                .ClickAsync();
        }

        await SaveButton.ClickAsync();
    }

    // Briše konkretan Event i čeka završetak operacije.
    public async Task DeleteEventAsync(string eventName)
    {
        // Klik na korpu konkretnog Event-a.
        await DeleteButtonForEvent(eventName).ClickAsync();

        // Čekamo da se modal i crveno confirmation dugme pojave.
        await ConfirmDeleteButton.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        // Potvrđujemo trajno brisanje.
        await ConfirmDeleteButton.ClickAsync();

        // Čekamo da modal nestane pre dalje navigacije.
        await ConfirmationDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        // Proveravamo da je zapis uklonjen iz tabele.
        await EventRow(eventName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Expense Types stranicu.
    public async Task OpenExpenseTypesAsync()
    {
        await OpenAsync();
        await ConfigurationMenu.ClickAsync();
        await ExpenseTypesLink.ClickAsync();

        await ExpenseTypesHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Add Expense Type formu.
    public async Task OpenAddExpenseTypeFormAsync()
    {
        await AddButton.ClickAsync();

        await AddExpenseTypeHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava čuvanje prazne forme.
    public async Task SaveEmptyExpenseTypeFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Kreira novi Expense Type.
    public async Task CreateExpenseTypeAsync(
        string name,
        string description,
        bool active)
    {
        await ExpenseTypeNameInput.FillAsync(name);
        await ExpenseTypeDescriptionInput.FillAsync(description);

        var currentState =
            await ExpenseTypeActiveCheckbox.IsCheckedAsync();

        if (currentState != active)
        {
            await ExpenseTypeActiveCheckbox
                .Locator(
                    "xpath=following-sibling::span[contains(@class,'oxd-switch-input')]"
                )
                .ClickAsync();
        }

        await SaveButton.ClickAsync();
    }

    // Briše Expense Type i čeka da modal i zapis nestanu.
    public async Task DeleteExpenseTypeAsync(
        string expenseTypeName)
    {
        await DeleteButtonForExpenseType(expenseTypeName)
            .ClickAsync();

        await ConfirmDeleteButton.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ConfirmDeleteButton.ClickAsync();

        await ConfirmationDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        await ExpenseTypeRow(expenseTypeName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Submit Claim formu.
    public async Task OpenSubmitClaimAsync()
    {
        await OpenAsync();
        await SubmitClaimLink.ClickAsync();

        await CreateClaimRequestHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava kreiranje praznog Claim zahteva.
    public async Task CreateEmptyClaimRequestAsync()
    {
        await CreateClaimButton.ClickAsync();
    }

    // Kreira Claim zahtev sa ispravnim obaveznim podacima.
    public async Task CreateClaimRequestAsync(
        string eventName,
        string currency,
        string remarks)
    {
        await ClaimEventDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = eventName, Exact = true }
        ).ClickAsync();

        await ClaimCurrencyDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = currency, Exact = true }
        ).ClickAsync();

        await ClaimRemarksInput.FillAsync(remarks);
        await CreateClaimButton.ClickAsync();

        await SubmitClaimHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otkazuje kreirani Claim zahtev.
    public async Task CancelClaimRequestAsync()
    {
        await CancelClaimButton.ClickAsync();

        // Neke verzije OrangeHRM-a prikazuju confirmation modal.
        try
        {
            await ConfirmationDialog.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 3000
                }
            );

            await ConfirmCancelClaimButton.ClickAsync();

            await ConfirmationDialog.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 10000
                }
            );
        }
        catch (System.TimeoutException)
        {
            // Ako modal nije prikazan, Cancel je izvršen direktno.
        }

        // Status proveravamo u tačnom redu na My Claims stranici.
        await OpenMyClaimsAsync();
    }

    // Otvara listu zahteva trenutnog korisnika.
    public async Task OpenMyClaimsAsync()
    {
        await MyClaimsLink.ClickAsync();

        await MyClaimsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara formu za dodeljivanje Claim zahteva zaposlenom.
    public async Task OpenAssignClaimAsync()
    {
        await OpenAsync();
        await AssignClaimLink.ClickAsync();

        await CreateClaimRequestHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava kreiranje praznog zahteva za zaposlenog.
    public async Task CreateEmptyAssignedClaimAsync()
    {
        await CreateClaimButton.ClickAsync();
    }

    // Kreira Claim zahtev za određenog zaposlenog.
    public async Task CreateAssignedClaimAsync(
        string employeeSearchText,
        string fullEmployeeName,
        string eventName,
        string currency,
        string remarks)
    {
        await AssignClaimEmployeeInput.FillAsync(
            employeeSearchText
        );

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = fullEmployeeName, Exact = true }
        ).ClickAsync();

        await ClaimEventDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = eventName, Exact = true }
        ).ClickAsync();

        await ClaimCurrencyDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = currency, Exact = true }
        ).ClickAsync();

        await ClaimRemarksInput.FillAsync(remarks);
        await CreateClaimButton.ClickAsync();

        await AssignClaimHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Dodaje trošak dodeljenom Claim zahtevu.
    public async Task AddExpenseAsync(
        string expenseType,
        string date,
        string amount,
        string note)
    {
        await AddExpenseButton.ClickAsync();

        await AddExpenseHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ExpenseDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = expenseType, Exact = true }
        ).ClickAsync();

        await ExpenseDateInput.FillAsync(date);
        await ExpenseAmountInput.FillAsync(amount);
        await ExpenseNoteInput.FillAsync(note);

        await SaveButton.ClickAsync();

        await AddExpenseDialog.WaitForAsync(
        new()
          {
             State = WaitForSelectorState.Hidden,
             Timeout = 10000
          }
       );
    }

    // Šalje dodeljeni Claim zahtev.
    public async Task SubmitAssignedClaimAsync()
    {
        await SubmitClaimButton.ClickAsync();

        await ClaimStatusInput.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    #endregion
}