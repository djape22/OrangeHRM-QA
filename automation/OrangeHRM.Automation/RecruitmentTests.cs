using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class RecruitmentTests : PageTest
{
    // Prijavljuje administratora i otvara Recruitment/Candidates.
    private async Task<RecruitmentPage>
        LoginAndOpenRecruitmentAsync()
    {
        var loginPage = new LoginPage(Page);
        var recruitmentPage = new RecruitmentPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await recruitmentPage.OpenCandidatesAsync();

        return recruitmentPage;
    }

    // Pouzdano uklanja kandidata ako postoji.
    // Čeka učitavanje Candidates stranice i reda tabele.
    private async Task CleanupCandidateAsync(
        RecruitmentPage recruitmentPage,
        string candidateName)
    {
        await recruitmentPage.OpenCandidatesAsync();

        await recruitmentPage.CandidatesHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await recruitmentPage.ResetFiltersAsync();

        var candidateRow =
            recruitmentPage.CandidateRow(candidateName);

        try
        {
            // Čekamo da API učita kandidata u tabelu.
            await candidateRow.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            // Kandidat ne postoji — nema potrebe za brisanjem.
            return;
        }

        await recruitmentPage.DeleteCandidateAsync(candidateName);
    }

    // Pouzdano uklanja konkurs ako postoji.
    // Čeka učitavanje stranice i reda pre nego što proveri brisanje.
    private async Task CleanupVacancyAsync(
        RecruitmentPage recruitmentPage,
        string vacancyName)
    {
        await recruitmentPage.OpenVacanciesAsync();

        // Čekamo da se Vacancies stranica potpuno učita.
        await recruitmentPage.VacanciesHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        var vacancyRow =
            recruitmentPage.VacancyRow(vacancyName);

        try
        {
            // Za razliku od CountAsync(), WaitForAsync čeka da API
            // učita podatke i da se traženi red pojavi u tabeli.
            await vacancyRow.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            // Konkurs ne postoji — cleanup nema šta da briše.
            return;
        }

        await recruitmentPage.DeleteVacancyAsync(vacancyName);
    }

    [Test]
    public async Task
        TC_RECRUITMENT_SMOKE_001_AdminCanOpenCandidatesPage()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        // Proveravamo da je otvorena prava stranica.
        await Expect(recruitmentPage.CandidatesHeading)
            .ToBeVisibleAsync();

        // Proveravamo osnovne kontrole stranice.
        await Expect(recruitmentPage.SearchButton)
            .ToBeVisibleAsync();

        await Expect(recruitmentPage.ResetButton)
            .ToBeVisibleAsync();

        await Expect(recruitmentPage.AddButton)
            .ToBeVisibleAsync();

        await Expect(recruitmentPage.CandidateNameInput)
            .ToBeVisibleAsync();

        await Expect(recruitmentPage.KeywordsInput)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
    TC_RECRUITMENT_VALIDATION_001_RequiredFieldsAreDisplayed()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        await recruitmentPage.OpenAddCandidateFormAsync();

        await Expect(recruitmentPage.AddCandidateHeading)
            .ToBeVisibleAsync();

        // Consent je opcion i podrazumevano mora biti isključen.
        await Expect(recruitmentPage.ConsentCheckbox)
            .Not.ToBeCheckedAsync();

        // Pokušavamo da sačuvamo potpuno praznu formu.
        await recruitmentPage.SaveEmptyCandidateFormAsync();

        // First Name, Last Name i Email moraju prijaviti grešku.
        await Expect(recruitmentPage.RequiredMessages)
            .ToHaveCountAsync(3);

        // Ostajemo na Add Candidate formi jer unos nije validan.
        await Expect(recruitmentPage.AddCandidateHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
    TC_RECRUITMENT_CANDIDATE_001_CreateAndDeleteCandidate()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var firstName = "QA";
        var middleName = "Auto";
        var lastName = $"Candidate{uniqueCode}";
        var candidateName =
            $"{firstName} {middleName} {lastName}";

        var email =
            $"qa.candidate.{uniqueCode.ToLowerInvariant()}@example.test";

        var candidateCreated = false;

        try
        {
            await recruitmentPage.OpenAddCandidateFormAsync();

            // Kreiramo kandidata sa jedinstvenim podacima.
            await recruitmentPage.CreateCandidateAsync(
                firstName,
                middleName,
                lastName,
                email
            );

            candidateCreated = true;

            await Expect(recruitmentPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            await Expect(recruitmentPage.CandidateProfileHeading)
                .ToBeVisibleAsync();

            // Vraćamo se na Candidates listu.
            await recruitmentPage.OpenCandidatesAsync();

            await Expect(
                recruitmentPage.CandidateRow(candidateName)
            ).ToBeVisibleAsync();

            // Brišemo testnog kandidata.
            await recruitmentPage.DeleteCandidateAsync(candidateName);

            candidateCreated = false;

            await Expect(recruitmentPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(
                recruitmentPage.CandidateRow(candidateName)
            ).ToHaveCountAsync(0);
        }
        finally
        {
            // Cleanup se izvršava i posle PASS i posle FAIL rezultata.
            if (candidateCreated)
            {
                await CleanupCandidateAsync(
                    recruitmentPage,
                    candidateName
                );
            }
        }
    }

    [Test]
    public async Task
    TC_RECRUITMENT_FILTER_001_SearchCandidateByName()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        // Jedinstveno prvo ime koristimo kao parcijalni search tekst.
        var firstName = $"QA{uniqueCode}";
        var middleName = "Filter";
        var lastName = "Candidate";

        var candidateName =
            $"{firstName} {middleName} {lastName}";

        var email =
            $"qa.filter.{uniqueCode.ToLowerInvariant()}@example.test";

        var candidateCreated = false;

        try
        {
            await recruitmentPage.OpenAddCandidateFormAsync();

            // Kreiramo nezavisan testni podatak.
            await recruitmentPage.CreateCandidateAsync(
                firstName,
                middleName,
                lastName,
                email
            );

            candidateCreated = true;

            await Expect(recruitmentPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // Otvaramo listu i osvežavamo podatke za autocomplete API.
            await recruitmentPage.OpenCandidatesAsync();
            await Page.ReloadAsync();

            // Unosimo samo jedinstveno prvo ime,
            // a zatim biramo puno ime iz autocomplete liste.
            await recruitmentPage.SearchByCandidateNameAsync(
                firstName,
                candidateName
            );

            await Expect(
                recruitmentPage.CandidateRow(candidateName)
            ).ToBeVisibleAsync();

            // Brišemo testnog kandidata.
            await recruitmentPage.DeleteCandidateAsync(candidateName);

            candidateCreated = false;

            await Expect(recruitmentPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();
        }
        finally
        {
            if (candidateCreated)
            {
                await CleanupCandidateAsync(
                    recruitmentPage,
                    candidateName
                );
            }
        }
    }

    [Test]
    public async Task
    TC_RECRUITMENT_SMOKE_002_AdminCanOpenVacanciesPage()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        await recruitmentPage.OpenVacanciesAsync();

        // Proveravamo da je otvorena prava stranica.
        await Expect(recruitmentPage.VacanciesHeading)
            .ToBeVisibleAsync();

        // Koristimo postojeće zajedničke kontrole.
        await Expect(recruitmentPage.SearchButton)
            .ToBeVisibleAsync();

        await Expect(recruitmentPage.ResetButton)
            .ToBeVisibleAsync();

        await Expect(recruitmentPage.AddButton)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
    TC_RECRUITMENT_VACANCY_VALIDATION_001_RequiredFieldsAreDisplayed()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        await recruitmentPage.OpenVacanciesAsync();
        await recruitmentPage.OpenAddVacancyFormAsync();

        await Expect(recruitmentPage.AddVacancyHeading)
            .ToBeVisibleAsync();

        // Na formi moraju postojati Active i Publish switch.
        await Expect(recruitmentPage.VacancyConfigurationCheckboxes)
            .ToHaveCountAsync(2);

        // Oba switch-a su podrazumevano uključena.
        await Expect(
            recruitmentPage.VacancyConfigurationCheckboxes.Nth(0)
        ).ToBeCheckedAsync();

        await Expect(
            recruitmentPage.VacancyConfigurationCheckboxes.Nth(1)
        ).ToBeCheckedAsync();

        // Pokušavamo čuvanje prazne forme.
        await recruitmentPage.SaveEmptyVacancyFormAsync();

        // Vacancy Name, Job Title i Hiring Manager su obavezni.
        await Expect(recruitmentPage.RequiredMessages)
            .ToHaveCountAsync(3);

        // Nevalidna forma mora ostati otvorena.
        await Expect(recruitmentPage.AddVacancyHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
    TC_RECRUITMENT_VACANCY_001_CreateAndDeleteVacancy()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var vacancyName =
            $"QA Automation Vacancy {uniqueCode}";

        var vacancyCreated = false;

        try
        {
            await recruitmentPage.OpenVacanciesAsync();
            await recruitmentPage.OpenAddVacancyFormAsync();

            await recruitmentPage.CreateVacancyAsync(
                vacancyName,
                TestSettings.TestJobTitle,
                TestSettings.TestSupervisorName,
                "1",
                "QA automated recruitment vacancy"
            );

            vacancyCreated = true;

            // Edit Vacancy stranica potvrđuje uspešno kreiranje.
            await Expect(recruitmentPage.EditVacancyHeading)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            await Expect(recruitmentPage.VacancyNameInput)
                .ToHaveValueAsync(vacancyName);

            await Expect(recruitmentPage.EditVacancyHeading)
                .ToBeVisibleAsync();

            // Otvaramo listu i proveravamo sačuvani konkurs.
            await recruitmentPage.OpenVacanciesAsync();

            var vacancyRow =
                recruitmentPage.VacancyRow(vacancyName);

            await Expect(vacancyRow)
                .ToBeVisibleAsync();

            await Expect(vacancyRow)
                .ToContainTextAsync(TestSettings.TestJobTitle);

            await Expect(vacancyRow)
                .ToContainTextAsync(TestSettings.TestSupervisorName);

            await Expect(vacancyRow)
                .ToContainTextAsync("Active");

            // Brišemo privremeni konkurs.
            await recruitmentPage.DeleteVacancyAsync(vacancyName);

            vacancyCreated = false;

            await Expect(recruitmentPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(vacancyRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            if (vacancyCreated)
            {
                await CleanupVacancyAsync(
                    recruitmentPage,
                    vacancyName
                );
            }
        }
    }

    [Test]
    public async Task
TC_RECRUITMENT_E2E_001_PublicApplicationCanBeShortlisted()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        // Jedinstveni podaci sprečavaju konflikt sa ranijim testovima.
        var vacancyName =
            $"QA Public Vacancy {uniqueCode}";

        var firstName = $"QA{uniqueCode}";
        var middleName = "Public";
        var lastName = "Candidate";

        var candidateName =
            $"{firstName} {middleName} {lastName}";

        var email =
            $"qa.public.{uniqueCode.ToLowerInvariant()}@example.test";

        var shortlistNotes =
            $"QA candidate shortlisted {uniqueCode}";

        // Kreiramo privremeni tekstualni CV.
        var resumePath = Path.Combine(
            Path.GetTempPath(),
            $"qa_test_resume_{uniqueCode}.txt"
        );

        await File.WriteAllTextAsync(
            resumePath,
            "QA automation test resume."
        );

        IPage? publicPage = null;

        var vacancyCreated = false;
        var candidateCreated = false;

        try
        {
            // 1. Administrator kreira i objavljuje konkurs.
            await recruitmentPage.OpenVacanciesAsync();
            await recruitmentPage.OpenAddVacancyFormAsync();

            await recruitmentPage.CreateVacancyAsync(
                vacancyName,
                TestSettings.TestJobTitle,
                TestSettings.TestSupervisorName,
                "1",
                "QA public end-to-end vacancy"
            );

            vacancyCreated = true;

            await Expect(recruitmentPage.EditVacancyHeading)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            await Expect(recruitmentPage.VacancyNameInput)
                .ToHaveValueAsync(vacancyName);

            // 2. Otvaramo novu browser stranicu za javnog kandidata.
            // Admin stranica ostaje otvorena i prijavljena.
            publicPage = await Context.NewPageAsync();

            var publicRecruitmentPage =
                new PublicRecruitmentPage(publicPage);

            await publicRecruitmentPage.OpenJobsAsync();

            await publicRecruitmentPage
                .OpenApplicationFormAsync(vacancyName);

            await Expect(
                publicRecruitmentPage.ApplicationHeading(vacancyName)
            ).ToBeVisibleAsync();

            // 3. Kandidat popunjava formu i šalje prijavu sa CV-jem.
            await publicRecruitmentPage.SubmitApplicationAsync(
                firstName,
                middleName,
                lastName,
                email,
                resumePath,
                "QA, Playwright, Automation",
                "Automated public recruitment application"
            );

            await Expect(
                publicRecruitmentPage.ApplicationReceivedMessage
            ).ToBeVisibleAsync(new() { Timeout = 10000 });

            // Prijava je već kreirana i od ovog trenutka mora biti očišćena.
            candidateCreated = true;

            await Expect(
                publicRecruitmentPage.ApplicationSubmittedMessage
            ).ToBeVisibleAsync();

            await publicRecruitmentPage.OkButton.ClickAsync();

            // Javna stranica više nije potrebna.
            await publicPage.CloseAsync();
            publicPage = null;

            // 4. Administrator proverava pristiglu prijavu.
            await recruitmentPage.OpenCandidatesAsync();
            await Page.ReloadAsync();

            await recruitmentPage.SearchByCandidateNameAsync(
                firstName,
                candidateName
            );

            var candidateRow =
                recruitmentPage.CandidateRow(candidateName);

            await Expect(candidateRow)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            await Expect(candidateRow)
                .ToContainTextAsync(vacancyName);

            await Expect(candidateRow)
                .ToContainTextAsync("Application Initiated");

            // 5. Administrator otvara profil kandidata.
            await recruitmentPage.OpenCandidateDetailsAsync(
                candidateName
            );

            await Expect(recruitmentPage.ApplicationStageHeading)
                .ToBeVisibleAsync();

            await Expect(
                recruitmentPage.ApplicationStatus(
                    "Application Initiated"
                )
            ).ToBeVisibleAsync();

            // 6. Administrator stavlja kandidata u uži izbor.
            await recruitmentPage.ShortlistCandidateAsync(
                shortlistNotes
            );

            await Expect(
                recruitmentPage.ApplicationStatus("Shortlisted")
            ).ToBeVisibleAsync(new() { Timeout = 10000 });

            await Expect(
                recruitmentPage.CandidateHistoryRow("Shortlisted")
            ).ToBeVisibleAsync();
        }
        finally
        {
            // Zatvaramo javnu stranicu ako je test ranije pao.
            if (publicPage is not null)
            {
                await publicPage.CloseAsync();
            }

            // Kandidata brišemo pre konkursa zbog njihove povezanosti.
            if (candidateCreated)
            {
                await CleanupCandidateAsync(
                    recruitmentPage,
                    candidateName
                );
            }

            if (vacancyCreated)
            {
                await CleanupVacancyAsync(
                    recruitmentPage,
                    vacancyName
                );
            }

            // Uklanjamo privremeni CV sa računara.
            if (File.Exists(resumePath))
            {
                File.Delete(resumePath);
            }
        }
    }

    [Test]
    public async Task TC_RECRUITMENT_VACANCY_002_UpdateVacancy()
    {
        var recruitmentPage =
            await LoginAndOpenRecruitmentAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var vacancyName =
            $"QA Edit Vacancy {uniqueCode}";

        var originalDescription =
            "Original vacancy description";

        var updatedDescription =
            "Updated vacancy description";

        var vacancyCreated = false;

        try
        {
            // 1. Kreiramo nezavisan privremeni konkurs.
            await recruitmentPage.OpenVacanciesAsync();
            await recruitmentPage.OpenAddVacancyFormAsync();

            await recruitmentPage.CreateVacancyAsync(
                vacancyName,
                TestSettings.TestJobTitle,
                TestSettings.TestSupervisorName,
                "1",
                originalDescription
            );

            vacancyCreated = true;

            await Expect(recruitmentPage.EditVacancyHeading)
                .ToBeVisibleAsync(new() { Timeout = 10000 });

            await Expect(recruitmentPage.VacancyNameInput)
                .ToHaveValueAsync(vacancyName);

            // 2. Vraćamo se na listu i otvaramo konkurs olovkom.
            await recruitmentPage.OpenVacanciesAsync();

            await Expect(recruitmentPage.VacancyRow(vacancyName))
                .ToBeVisibleAsync();

            await recruitmentPage.OpenVacancyDetailsAsync(
                vacancyName
            );

            await Expect(recruitmentPage.EditVacancyHeading)
                .ToBeVisibleAsync();

            // 3. Menjamo broj pozicija i opis konkursa.
            await recruitmentPage.UpdateVacancyAsync(
                "2",
                updatedDescription
            );

            // Proveravamo trenutno prikazane sačuvane vrednosti.
            await Expect(recruitmentPage.NumberOfPositionsInput)
                .ToHaveValueAsync("2");

            await Expect(recruitmentPage.VacancyDescriptionInput)
                .ToHaveValueAsync(updatedDescription);

            // 4. Napuštamo formu i ponovo je otvaramo.
            // Ovo potvrđuje persistence, odnosno da su podaci
            // stvarno sačuvani, a ne samo prikazani u formi.
            await recruitmentPage.OpenVacanciesAsync();

            await recruitmentPage.OpenVacancyDetailsAsync(
                vacancyName
            );

            await Expect(recruitmentPage.NumberOfPositionsInput)
                .ToHaveValueAsync("2");

            await Expect(recruitmentPage.VacancyDescriptionInput)
                .ToHaveValueAsync(updatedDescription);

            // 5. Brišemo privremeni konkurs.
            await recruitmentPage.OpenVacanciesAsync();
            await recruitmentPage.DeleteVacancyAsync(vacancyName);

            vacancyCreated = false;

            await Expect(recruitmentPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(recruitmentPage.VacancyRow(vacancyName))
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Ako test padne posle kreiranja,
            // uklanjamo konkurs da ne ostane testni podatak.
            if (vacancyCreated)
            {
                await CleanupVacancyAsync(
                    recruitmentPage,
                    vacancyName
                );
            }
        }
    }
}