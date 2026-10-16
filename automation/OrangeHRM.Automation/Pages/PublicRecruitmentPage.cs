using Microsoft.Playwright;
using OrangeHRM.Automation.Configuration;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za javnu Recruitment stranicu.
/// Koristi je kandidat koji nije prijavljen u admin panel.
/// </summary>
public class PublicRecruitmentPage
{
    private readonly IPage _page;

    public PublicRecruitmentPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Naslov konkretnog konkursa na javnoj stranici.
    public ILocator VacancyTitle(string vacancyName) =>
        _page.GetByText(
            vacancyName,
            new() { Exact = true }
        );

    // Pronalazi celu karticu koja sadrži traženi konkurs.
    public ILocator VacancyCard(string vacancyName) =>
        VacancyTitle(vacancyName)
            .Locator(
                "xpath=ancestor::div[contains(@class,'orangehrm-vacancy-card')][1]"
            );

    // Pronalazi Apply dugme samo unutar kartice traženog konkursa.
    public ILocator ApplyButtonForVacancy(string vacancyName) =>
        VacancyCard(vacancyName)
            .GetByRole(
                AriaRole.Button,
                new() { Name = "Apply", Exact = true }
            );

    // Naslov forme za prijavu na određeni konkurs.
    public ILocator ApplicationHeading(string vacancyName) =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = $"Apply for {vacancyName}",
                Exact = true
            }
        );

    // Polja za ime kandidata.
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

    // Polje za dodavanje CV dokumenta.
    public ILocator ResumeInput =>
        _page.Locator("input[type='file']");

    // Opciono Keywords polje.
    public ILocator KeywordsInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Keywords" })
            .Locator("input");

    // Opciono Notes polje.
    public ILocator NotesInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Notes" })
            .Locator("textarea");

    // Dugme koje šalje prijavu.
    public ILocator SubmitButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Submit", Exact = true }
        );

    // Naslov modalnog prozora nakon uspešne prijave.
    public ILocator ApplicationReceivedMessage =>
        _page.GetByText(
            "Application Received",
            new() { Exact = true }
        );

    // Tekst potvrde uspešnog slanja prijave.
    public ILocator ApplicationSubmittedMessage =>
        _page.GetByText(
            "Your application has been submitted successfully",
            new() { Exact = true }
        );

    // Zatvara modalni prozor.
    public ILocator OkButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Ok", Exact = true }
        );

    #endregion

    #region Actions

    // Otvara javnu stranicu sa objavljenim konkursima.
    public async Task OpenJobsAsync()
    {
        var jobsUrl =
            $"{TestSettings.BaseUrl.TrimEnd('/')}" +
            "/web/index.php/recruitmentApply/jobs.html";

        await _page.GotoAsync(jobsUrl);
    }

    // Pronalazi određeni konkurs i klikće njegovo Apply dugme.
    public async Task OpenApplicationFormAsync(
        string vacancyName)
    {
        await VacancyCard(vacancyName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ApplyButtonForVacancy(vacancyName).ClickAsync();
    }

    // Popunjava i šalje javnu prijavu kandidata.
    public async Task SubmitApplicationAsync(
        string firstName,
        string middleName,
        string lastName,
        string email,
        string resumePath,
        string keywords,
        string notes)
    {
        await FirstNameInput.FillAsync(firstName);
        await MiddleNameInput.FillAsync(middleName);
        await LastNameInput.FillAsync(lastName);
        await EmailInput.FillAsync(email);

        // Playwright postavlja privremeni CV u file input.
        await ResumeInput.SetInputFilesAsync(resumePath);

        await KeywordsInput.FillAsync(keywords);
        await NotesInput.FillAsync(notes);

        await SubmitButton.ClickAsync();
    }

    #endregion
}