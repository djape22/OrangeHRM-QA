using Microsoft.Playwright;
using Microsoft.VisualBasic.FileIO;
using System.Reflection.Metadata;
namespace OrangeHRM.Automation.Pages;

///<summary>
///Page Object Model za Maintenance modul.
/// </summary>

public class MaintenancePage
{
    //Pravimo privatno polje _page koje pretstavlja trenutno otvorenu stranicu browsera.
    //private — koristi se samo unutar klase MaintenancePage.
    //readonly — vrednost se postavlja u konstruktoru i kasnije se ne može zameniti.
    //IPage — Playwright interfejs za browser stranicu.
    //_page — naziv našeg polja; donja crta označava privatno polje.
    private readonly IPage _page;
    //Page — prava otvorena stranica koju je napravio Playwright;
    //page — parametar koji je prima;
    //_page — mesto gde je čuvamo unutar MaintenancePage.
    //Konstruktor klase i poziva se kada napravimo objekat
    public MaintenancePage(IPage page)
    {
        _page = page;
    }
    #region Locators
    // Maintenance stavka u levom glavnom meniju.  _page.GetByRole: Pronalazi element prema njegovoj ulozi i nazivu koji korisnik vidi.
    // AriaRole.Link: Maintenance je link sa vidljivim nazivom. AriaRole opisuje ulogu koju element ima na web-stranici.
    // AriaRole.Button AriaRole.Link AriaRole.Heading AriaRole.Textbox AriaRole.Checkbox AriaRole.Option
    public ILocator MaintenanceMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Maintenance", Exact = true }
            );

    //Naslov bezbednosnog prozora za potvrdu identiteta.
    public ILocator AdministratorAccessHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Administrator Access", Exact = true }
        );
    //Polje za administratorsku lozinku. _page.Locator(...): Pronalazi element pomoću CSS ili XPath selektora, odnosno prema njegovoj HTML strukturi.
    public ILocator PasswordInput =>
        _page.Locator("Input[type='password']");

    //Dugme koje potvrdjuje administratorski pristup.
    public ILocator ConfirmButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Confirm", Exact = true }
            );

    //Validaciona poruka za prazno obavezno polje.
    public ILocator RequiredMessage =>
        _page.GetByText(
            "Required",
            new() { Exact = true }
            );

    // Poruka kada administratorska lozinka nije ispravna.
    public ILocator InvalidCredentialsMessage =>
        _page.GetByText(
            "Invalid credentials",
            new() { Exact = true }
        );

    // Naslov početne Maintenance stranice nakon uspešne potvrde.
    public ILocator PurgeEmployeeRecordsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Purge Employee Records", Exact = true }
        );

    // Informativna napomena o pristupu i brisanju podataka.
    public ILocator PrivacyNote =>
        _page.GetByText(
            "Users who seek access to their data",
            new() { Exact = false }
        );

    // Autocomplete polje za izbor bivšeg zaposlenog.
    public ILocator PastEmployeeInput =>
        _page.GetByPlaceholder("Type for hints...");

    // Search dugme na Purge Employee Records stranici.
    public ILocator SearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    // Purge Records dropdown u gornjoj navigaciji.
    public ILocator PurgeRecordsMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Purge Records" });

    // Candidate Records opcija iz dropdown menija.
    public ILocator CandidateRecordsLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Candidate Records", Exact = true }
        );

    // Naslov Purge Candidate Records stranice.
    public ILocator PurgeCandidateRecordsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Purge Candidate Records", Exact = true }
        );

    // Access Records stavka u gornjoj navigaciji.
    public ILocator AccessRecordsMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Access Records" });

    // Naslov stranice za preuzimanje ličnih podataka.
    public ILocator DownloadPersonalDataHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Download Personal Data", Exact = true }
        );

    // Employee Name autocomplete polje na Access Records stranici.
    public ILocator AccessEmployeeInput =>
        _page.GetByPlaceholder("Type for hints...");

    // Naslov odeljka koji prikazuje pronađenog zaposlenog.
    public ILocator SelectedEmployeeHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Selected Employee", Exact = true }
        );

    // Employee Id prikazanog zaposlenog.
    public ILocator SelectedEmployeeIdInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Id" })
            .Locator("input");

    // Dugme za preuzimanje ličnih podataka.
    public ILocator DownloadButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Download", Exact = true }
        );

    // Dugme za trajno brisanje izabranog bivšeg zaposlenog.
    public ILocator PurgeButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Purge", Exact = true }
        );

    // Vidljivi modal za potvrdu trajnog brisanja.
    public ILocator PurgeConfirmationDialog =>
        _page.Locator("div[role='dialog']:visible");

    // Dugme za potvrdu trajnog brisanja zaposlenog.
    public ILocator ConfirmPurgeButton =>
        PurgeConfirmationDialog.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Purge", Exact = true }
        );

    // Ime trenutno izabranog zaposlenog.
    public ILocator SelectedEmployeeName(string employeeName) =>
        _page.GetByText(
            employeeName,
            new() { Exact = true }
        );

    // Autocomplete polje Vacancy na Purge Candidate Records stranici.
    public ILocator CandidateVacancyInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Vacancy" })
            .Locator("input");

    // Red kandidata pronađenog za izabrani konkurs.
    public ILocator CandidateRecordRow(string candidateName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = candidateName });

    // Dugme za trajno brisanje svih pronađenih kandidata.
    public ILocator PurgeAllButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Purge All", Exact = true }
        );

    // Vidljivi modal za potvrdu brisanja kandidata.
    public ILocator CandidatePurgeDialog =>
        _page.Locator("div[role='dialog']:visible");

    // Yes, Purge unutar otvorenog Candidate modala.
    public ILocator ConfirmCandidatePurgeButton =>
        CandidatePurgeDialog.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Purge", Exact = true }
        );

    // Potvrda uspešnog brisanja kandidata.
    public ILocator SuccessfullyPurgedMessage =>
        _page.GetByText(
            "Successfully Purged",
            new() { Exact = true }
        );

    #endregion

    #region Actions
    //Otvara Maintenance modul i ceka Administrator Access prozor
    //public — metodu možemo pozvati iz druge klase, na primer iz MaintenanceTests.
    //Task — metoda predstavlja posao koji će biti završen u budućnosti. Ne vraća konkretnu vrednost.
    //OpenAsync — naziv metode. Nastavak Async je pravilo imenovanja asinhronih metoda. () — metoda trenutno ne prima parametre.
    public async Task OpenAsync()
    {
        //klikne Maintenance i čeka da se klik završi. await znači: Sačekaj da se ova operacija završi, pa tek onda nastavi na sledeći red.
        await MaintenanceMenu.ClickAsync();
        //čeka da se pojavi prozor Administrator Access.
        await AdministratorAccessHeading.WaitForAsync(
            new()
            {
                //Element postoji u HTML-u, ali ne mora biti vidljiv.
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }

            );
    }

    // Šalje praznu administratorsku lozinku
    // radi provere Required validacije.
    public async Task ConfirmWithEmptyPasswordAsync()
    {
        await PasswordInput.ClearAsync();
        await ConfirmButton.ClickAsync();
    }

    // Unosi prosleđenu lozinku i potvrđuje pristup.
    public async Task ConfirmWithPasswordAsync(string password)
    {
        await PasswordInput.FillAsync(password);
        await ConfirmButton.ClickAsync();
    }

    // Pokreće pretragu bez izbora bivšeg zaposlenog
    // radi provere Required validacije.
    public async Task SearchWithoutPastEmployeeAsync()
    {
        await PastEmployeeInput.ClearAsync();
        await SearchButton.ClickAsync();
    }

    // Otvara Purge Candidate Records stranicu.
    public async Task OpenCandidateRecordsAsync()
    {
        await PurgeRecordsMenu.ClickAsync();
        await CandidateRecordsLink.ClickAsync();

        await PurgeCandidateRecordsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokreće Candidate pretragu bez izabrane Vacancy vrednosti.
    public async Task SearchWithoutVacancyAsync()
    {
        await SearchButton.ClickAsync();
    }

    // Otvara Access Records stranicu.
    public async Task OpenAccessRecordsAsync()
    {
        await AccessRecordsMenu.ClickAsync();

        await DownloadPersonalDataHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokreće pretragu bez izabranog zaposlenog.
    public async Task SearchAccessRecordsWithoutEmployeeAsync()
    {
        await AccessEmployeeInput.ClearAsync();
        await SearchButton.ClickAsync();
    }

    // Pretražuje zaposlenog preko autocomplete polja.
    public async Task SearchAccessRecordsEmployeeAsync(
        string searchText,
        string fullEmployeeName)
    {
        await AccessEmployeeInput.FillAsync(searchText);

        var employeeOption =
            _page.Locator(".oxd-autocomplete-option")
                .Filter(new() { HasText = fullEmployeeName });

        await employeeOption.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await employeeOption.ClickAsync();
        await SearchButton.ClickAsync();

        await SelectedEmployeeHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Klikće Download i vraća podatke o preuzetoj datoteci.
    //Ovde Task<IDownload> znači da metoda asinhrono vraća objekat sa podacima o download-u, uključujući naziv datoteke.
    public async Task<IDownload> DownloadPersonalDataAsync()
    {
        return await _page.RunAndWaitForDownloadAsync(
            async () =>
            {
                await DownloadButton.ClickAsync();
            }
        );
    }

    // Pretražuje tačno određenog bivšeg zaposlenog.
    public async Task SearchPastEmployeeAsync(
        string searchText,
        string fullEmployeeName)
    {
        await PastEmployeeInput.FillAsync(searchText);

        var employeeOption =
            _page.Locator(".oxd-autocomplete-option")
                .Filter(new() { HasText = fullEmployeeName });

        await employeeOption.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await employeeOption.ClickAsync();
        await SearchButton.ClickAsync();

        await SelectedEmployeeHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Trajno briše trenutno izabranog bivšeg zaposlenog.
    public async Task PurgeSelectedEmployeeAsync()
    {
        await PurgeButton.ClickAsync();

        await PurgeConfirmationDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ConfirmPurgeButton.ClickAsync();

        await PurgeConfirmationDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        await SelectedEmployeeHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    public async Task SearchCandidatesByVacancyAsync(
    string vacancyName,
    string candidateName)
    {
        await CandidateVacancyInput.FillAsync(vacancyName);

        var vacancyOption =
            _page.Locator(".oxd-autocomplete-option")
                .Filter(new() { HasText = vacancyName });

        await vacancyOption.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await vacancyOption.ClickAsync();
        await SearchButton.ClickAsync();

        await CandidateRecordRow(candidateName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Trajno briše sve kandidate pronađene za izabrani konkurs.
    public async Task PurgeAllCandidatesAsync(
        string candidateName)
    {
        await PurgeAllButton.ClickAsync();

        await CandidatePurgeDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ConfirmCandidatePurgeButton.ClickAsync();

        await CandidatePurgeDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        await CandidateRecordRow(candidateName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }
    #endregion
}
