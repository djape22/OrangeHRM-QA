using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Recruitment modul.
/// Sadrži lokatore i akcije za Candidates stranicu.
/// </summary>
public class RecruitmentPage
{
    private readonly IPage _page;

    public RecruitmentPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Recruitment stavka u levom glavnom meniju.
    public ILocator RecruitmentMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Recruitment", Exact = true }
        );

    // Naslov početne Candidates stranice.
    public ILocator CandidatesHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Candidates", Exact = true }
        );

    // Dugme za pokretanje pretrage.
    public ILocator SearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    // Dugme za resetovanje filtera.
    public ILocator ResetButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Reset", Exact = true }
        );

    // Dugme za dodavanje novog kandidata.
    public ILocator AddButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }
        );

    // Filter Candidate Name.
    public ILocator CandidateNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Candidate Name" })
            .Locator("input");

    // Filter Keywords.
    public ILocator KeywordsInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Keywords" })
            .Locator("input");

    // Naslov forme za dodavanje kandidata.
    public ILocator AddCandidateHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Candidate", Exact = true }
        );

    // Polja Full Name sekcije.
    public ILocator FirstNameInput =>
        _page.GetByPlaceholder(
            "First Name",
            new() { Exact = true }
        );

    public ILocator MiddleNameInput =>
        _page.GetByPlaceholder(
            "Middle Name",
            new() { Exact = true }
        );

    public ILocator LastNameInput =>
        _page.GetByPlaceholder(
            "Last Name",
            new() { Exact = true }
        );

    // Obavezno Email polje.
    public ILocator EmailInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Email" })
            .Locator("input");

    // Dugme za čuvanje kandidata.
    public ILocator SaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Validacione poruke praznih obaveznih polja.
    public ILocator RequiredMessages =>
        _page.GetByText(
            "Required",
            new() { Exact = true }
        );

    // Consent checkbox, podrazumevano isključen.
    public ILocator ConsentCheckbox =>
        _page.GetByRole(AriaRole.Checkbox);

    // Naslov detalja uspešno kreiranog kandidata.
    public ILocator CandidateProfileHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Candidate Profile", Exact = true }
        );

    // Toast poruke.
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

    // Red kandidata u Candidates tabeli.
    public ILocator CandidateRow(string candidateName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = candidateName });

    // Korpa u redu konkretnog kandidata.
    public ILocator DeleteButtonForCandidate(string candidateName) =>
        CandidateRow(candidateName)
            .Locator("button:has(i.bi-trash)");

    // Potvrda brisanja.
    public ILocator ConfirmDeleteButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Delete" }
        );

    // Vacancies stavka u gornjoj navigaciji Recruitment modula.
    public ILocator VacanciesLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Vacancies", Exact = true }
        );

    // Naslov Vacancies stranice.
    public ILocator VacanciesHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Vacancies", Exact = true }
        );

    // Naslov forme za dodavanje konkursa.
    public ILocator AddVacancyHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Vacancy", Exact = true }
        );

    // Obavezno polje Vacancy Name.
    public ILocator VacancyNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Vacancy Name" })
            .Locator("input");

    // Obavezna Job Title padajuća lista.
    public ILocator VacancyJobTitleDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Job Title" })
            .Locator(".oxd-select-text");

    // Obavezno autocomplete polje Hiring Manager.
    public ILocator HiringManagerInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Hiring Manager" })
            .Locator("input");

    // Dva switch-a: Active i Publish.
    public ILocator VacancyConfigurationCheckboxes =>
        _page.GetByRole(AriaRole.Checkbox);

    // Opciono polje Description.
    public ILocator VacancyDescriptionInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Description" })
            .Locator("textarea");

    // Broj otvorenih pozicija.
    public ILocator NumberOfPositionsInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Number of Positions" })
            .Locator("input");

    // Naslov detalja uspešno kreiranog konkursa.
    public ILocator EditVacancyHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Edit Vacancy", Exact = true }
        );

    // Red konkretnog konkursa u tabeli.
    public ILocator VacancyRow(string vacancyName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = vacancyName });

    // Korpa u redu konkretnog konkursa.
    public ILocator DeleteButtonForVacancy(string vacancyName) =>
        VacancyRow(vacancyName)
            .Locator("button:has(i.bi-trash)");


    // Ikonica oka otvara profil konkretnog kandidata.
    public ILocator ViewButtonForCandidate(string candidateName) =>
        CandidateRow(candidateName)
            .Locator("button:has(i.bi-eye-fill)");

    // Naslov Application Stage sekcije.
    public ILocator ApplicationStageHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Application Stage", Exact = true }
        );

    // Pronalazi trenutno stanje prijave kandidata.
    public ILocator ApplicationStatus(string status) =>
        _page.GetByText(
            $"Status: {status}",
            new() { Exact = true }
        );

    // Dugme kojim administrator stavlja kandidata u uži izbor.
    public ILocator ShortlistButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Shortlist", Exact = true }
        );

    // Naslov forme za Shortlist akciju.
    public ILocator ShortlistCandidateHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Shortlist Candidate", Exact = true }
        );

    // Opciono polje za napomenu prilikom Shortlist akcije.
    public ILocator ShortlistNotesInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Notes" })
            .Locator("textarea");

    // Proverava zapis u istoriji kandidata.
    public ILocator CandidateHistoryRow(string expectedText) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = expectedText });

    // Olovka otvara Edit Vacancy formu konkretnog konkursa.
    public ILocator EditButtonForVacancy(string vacancyName) =>
        VacancyRow(vacancyName)
            .Locator("button:has(i.bi-pencil-fill)");

    // Pronalazi celu karticu koja sadrži naziv traženog konkursa.
    public ILocator VacancyCard(string vacancyName) =>
        _page.Locator(".orangehrm-vacancy-card")
            .Filter(new() { HasText = vacancyName });

    // Apply dugme samo unutar kartice traženog konkursa.
    public ILocator ApplyButtonForVacancy(string vacancyName) =>
        VacancyCard(vacancyName)
            .GetByRole(
                AriaRole.Button,
                new() { Name = "Apply", Exact = true }
            );

    // Vacancy dropdown na Add Candidate formi.
    public ILocator CandidateVacancyDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Vacancy" })
            .Locator(".oxd-select-text");

    #endregion

    #region Actions

    // Otvara Recruitment modul, koji podrazumevano prikazuje Candidates.
    public async Task OpenCandidatesAsync()
    {
        await RecruitmentMenu.ClickAsync();
    }

    // Otvara Add Candidate formu.
    public async Task OpenAddCandidateFormAsync()
    {
        await AddButton.ClickAsync();
    }

    // Pokušava čuvanje prazne forme radi validacije.
    public async Task SaveEmptyCandidateFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Kreira kandidata sa obaveznim podacima.
    public async Task CreateCandidateAsync(
        string firstName,
        string middleName,
        string lastName,
        string email)
    {
        await FirstNameInput.FillAsync(firstName);
        await MiddleNameInput.FillAsync(middleName);
        await LastNameInput.FillAsync(lastName);
        await EmailInput.FillAsync(email);

        await SaveButton.ClickAsync();
    }

    // Briše kandidata i čeka da njegov red nestane.
    public async Task DeleteCandidateAsync(string candidateName)
    {
        await DeleteButtonForCandidate(candidateName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await CandidateRow(candidateName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Pretražuje kandidata pomoću parcijalnog unosa,
    // zatim bira tačnu vrednost iz autocomplete liste.
    public async Task SearchByCandidateNameAsync(
        string searchText,
        string fullCandidateName)
    {
        await CandidateNameInput.FillAsync(searchText);

        await _page.GetByRole(
            AriaRole.Option,
            new()
            {
                Name = fullCandidateName,
                Exact = true
            }
        ).ClickAsync();

        await SearchButton.ClickAsync();
    }

    // Briše sve aktivne filtere i vraća početnu listu.
    public async Task ResetFiltersAsync()
    {
        await ResetButton.ClickAsync();
    }

    // Otvara Recruitment pa Vacancies stranicu.
    public async Task OpenVacanciesAsync()
    {
        await RecruitmentMenu.ClickAsync();
        await VacanciesLink.ClickAsync();
    }

    // Otvara Add Vacancy formu.
    public async Task OpenAddVacancyFormAsync()
    {
        await AddButton.ClickAsync();
    }

    // Pokušava da sačuva praznu Vacancy formu.
    public async Task SaveEmptyVacancyFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Kreira konkurs i povezuje ga sa radnim mestom
    // i postojećim zaposlenim koji je Hiring Manager.
    public async Task CreateVacancyAsync(
        string vacancyName,
        string jobTitle,
        string hiringManager,
        string numberOfPositions,
        string description)
    {
        await VacancyNameInput.FillAsync(vacancyName);

        // Job Title je obična padajuća lista.
        await VacancyJobTitleDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = jobTitle, Exact = true }
        ).ClickAsync();

        // Hiring Manager je autocomplete polje.
        await HiringManagerInput.FillAsync(hiringManager);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = hiringManager, Exact = true }
        ).ClickAsync();

        await NumberOfPositionsInput.FillAsync(numberOfPositions);
        await VacancyDescriptionInput.FillAsync(description);

        await SaveButton.ClickAsync();
    }

    // Briše konkurs i čeka da njegov red nestane.
    public async Task DeleteVacancyAsync(string vacancyName)
    {
        await DeleteButtonForVacancy(vacancyName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await VacancyRow(vacancyName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara profil kandidata klikom na ikonicu oka.
    public async Task OpenCandidateDetailsAsync(
        string candidateName)
    {
        await ViewButtonForCandidate(candidateName).ClickAsync();
    }

    // Menja status kandidata iz Application Initiated u Shortlisted.
    public async Task ShortlistCandidateAsync(string notes)
    {
        await ShortlistButton.ClickAsync();

        await ShortlistCandidateHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ShortlistNotesInput.FillAsync(notes);
        await SaveButton.ClickAsync();
    }

    // Otvara postojeći konkurs preko ikonice olovke.
    public async Task OpenVacancyDetailsAsync(string vacancyName)
    {
        await EditButtonForVacancy(vacancyName).ClickAsync();
    }

    // Menja broj pozicija i opis simuliranjem stvarnog unosa
    // preko tastature, kako bi Vue registrovao sve događaje.
    public async Task UpdateVacancyAsync(
        string numberOfPositions,
        string description)
    {
        // Kliknemo polje, označimo postojeću vrednost i brišemo je.
        await NumberOfPositionsInput.ClickAsync();
        await NumberOfPositionsInput.PressAsync("Control+A");
        await NumberOfPositionsInput.PressAsync("Backspace");

        // Unos znak po znak aktivira keyboard/input događaje.
        await NumberOfPositionsInput.PressSequentiallyAsync(
            numberOfPositions,
            new() { Delay = 100 }
        );

        // Uklanjamo fokus da forma registruje novu vrednost.
        await NumberOfPositionsInput.PressAsync("Tab");

        await VacancyDescriptionInput.ClickAsync();
        await VacancyDescriptionInput.PressAsync("Control+A");
        await VacancyDescriptionInput.PressAsync("Backspace");

        await VacancyDescriptionInput.PressSequentiallyAsync(
            description,
            new() { Delay = 20 }
        );

        await VacancyDescriptionInput.PressAsync("Tab");

        await SaveButton.ClickAsync();

        // Čekamo potvrdu da je backend prihvatio izmenu.
        await SuccessfullySavedMessage.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Kreira kandidata i povezuje ga sa određenim konkursom.
    public async Task CreateCandidateForVacancyAsync(
        string firstName,
        string middleName,
        string lastName,
        string email,
        string vacancyName)
    {
        await FirstNameInput.FillAsync(firstName);
        await MiddleNameInput.FillAsync(middleName);
        await LastNameInput.FillAsync(lastName);

        await CandidateVacancyDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new()
            {
                Name = vacancyName,
                Exact = true
            }
        ).ClickAsync();

        await EmailInput.FillAsync(email);
        await SaveButton.ClickAsync();

        await SuccessfullySavedMessage.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    #endregion
}