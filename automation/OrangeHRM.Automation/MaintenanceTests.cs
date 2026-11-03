using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

using static Microsoft.Playwright.Assertions;

namespace OrangeHRM.Automation;
//kutija sa testovima;
[TestFixture]
public class MaintenanceTests : PageTest
{
    //Prijavljuje administratora i vraca Maintenance Page Object.
    //Sačekaj završetak metode, a zatim vrati MaintenancePage.
    //Login govori šta metoda radi, a Async označava da je asinhrona.
    private async Task<MaintenancePage> LoginAsync()
    {
        //Ova linija otvara početni URL OrangeHRM aplikacije. Page: Browser stranica koju smo dobili nasleđivanjem PageTest
        //GotoAsync(...): Playwrightova metoda koja otvara URL. TestSettings.BaseUrl: Adresa aplikacije (http://localhost:8080)
        await Page.GotoAsync(TestSettings.BaseUrl);

        //Ovim pravimo objekat klase LoginPage. loginPage: Naziv lokalne promenljive.
        //new LoginPage(Page): Pravimo novi objekat LoginPage i prosleđujemo mu trenutno otvorenu browser stranicu.
        var loginPage = new LoginPage(Page);

        //Pozivamo metodu LoginAsync iz klase LoginPage.
        await loginPage.LoginAsync(
            //Prosleđujemo administratorsko korisničko ime iz TestSettings.
            TestSettings.AdminUsername,
            //Prosleđujemo administratorsku lozinku iz TestSettings.
            TestSettings.AdminPassword
            );
        //Nakon uspešne prijave pravimo i vraćamo novi MaintenancePage. Pravimo Page Object za Maintenance koristeći istu otvorenu browser stranicu.
        //Zato test može da napiše: var maintenancePage = await LoginAsync(); Nakon izvršavanja, promenljiva maintenancePage dobija objekat:
        return new MaintenancePage(Page);

    }

    [Test]
    public async Task TC_MAINTENANCE_ACCESS_VALIDATION_001_PasswordIsRequired()
    {
        // Arrange: prijavljujemo administratora.
        var maintenancePage = await LoginAsync();

        // Act: otvaramo Maintenance modul.
        await maintenancePage.OpenAsync();

        // Assert: proveravamo da je otvoren security prozor.
        await Expect(maintenancePage.AdministratorAccessHeading)
            .ToBeVisibleAsync();

        // Act: potvrđujemo pristup bez lozinke.
        await maintenancePage.ConfirmWithEmptyPasswordAsync();

        // Assert: prazna lozinka mora prikazati Required.
        await Expect(maintenancePage.RequiredMessage)
            .ToBeVisibleAsync();

        // Korisnik mora ostati na Administrator Access prozoru.
        await Expect(maintenancePage.AdministratorAccessHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_MAINTENANCE_ACCESS_VALIDATION_002_InvalidPasswordIsRejected()
    {
        // Arrange: prijavljujemo administratora.
        var maintenancePage = await LoginAsync();

        await maintenancePage.OpenAsync();

        // Act: unosimo namerno pogrešnu lozinku.
        await maintenancePage.ConfirmWithPasswordAsync(
            "WrongPassword123!"
        );

        // Assert: pristup mora biti odbijen.
        await Expect(maintenancePage.InvalidCredentialsMessage)
            .ToBeVisibleAsync();

        // Administrator Access prozor mora ostati otvoren.
        await Expect(maintenancePage.AdministratorAccessHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_MAINTENANCE_ACCESS_001_ValidPasswordOpensMaintenance()
    {
        // Arrange
        var maintenancePage = await LoginAsync();

        await maintenancePage.OpenAsync();

        // Act: potvrđujemo identitet ispravnom lozinkom.
        await maintenancePage.ConfirmWithPasswordAsync(
            TestSettings.AdminPassword
        );

        // Assert: otvorena je početna Maintenance stranica.
        await Expect(maintenancePage.PurgeEmployeeRecordsHeading)
            .ToBeVisibleAsync();

        // Proveravamo da je prikazana informativna privacy napomena.
        await Expect(maintenancePage.PrivacyNote)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_MAINTENANCE_EMPLOYEE_VALIDATION_001_PastEmployeeIsRequired()
    {
        // Arrange
        var maintenancePage = await LoginAsync();

        await maintenancePage.OpenAsync();

        await maintenancePage.ConfirmWithPasswordAsync(
            TestSettings.AdminPassword
        );

        await Expect(maintenancePage.PurgeEmployeeRecordsHeading)
            .ToBeVisibleAsync();

        // Act
        await maintenancePage.SearchWithoutPastEmployeeAsync();

        // Assert
        await Expect(maintenancePage.RequiredMessage)
            .ToBeVisibleAsync();

        // Korisnik ostaje na istoj Maintenance stranici.
        await Expect(maintenancePage.PurgeEmployeeRecordsHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_MAINTENANCE_CANDIDATE_VALIDATION_001_VacancyIsRequired()
    {
        // Arrange
        var maintenancePage = await LoginAsync();

        await maintenancePage.OpenAsync();

        await maintenancePage.ConfirmWithPasswordAsync(
            TestSettings.AdminPassword
        );

        await maintenancePage.OpenCandidateRecordsAsync();

        // Act
        await maintenancePage.SearchWithoutVacancyAsync();

        // Assert
        await Expect(maintenancePage.RequiredMessage)
            .ToBeVisibleAsync();

        await Expect(maintenancePage.PurgeCandidateRecordsHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_MAINTENANCE_ACCESS_RECORDS_VALIDATION_001_EmployeeIsRequired()
    {
        // Arrange
        var maintenancePage = await LoginAsync();

        await maintenancePage.OpenAsync();

        await maintenancePage.ConfirmWithPasswordAsync(
            TestSettings.AdminPassword
        );

        await maintenancePage.OpenAccessRecordsAsync();

        // Act
        await maintenancePage
            .SearchAccessRecordsWithoutEmployeeAsync();

        // Assert
        await Expect(maintenancePage.RequiredMessage)
            .ToBeVisibleAsync();

        await Expect(maintenancePage.DownloadPersonalDataHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_MAINTENANCE_ACCESS_RECORDS_001_PersonalDataCanBeDownloaded()
    {
        // Arrange
        var maintenancePage = await LoginAsync();

        await maintenancePage.OpenAsync();

        await maintenancePage.ConfirmWithPasswordAsync(
            TestSettings.AdminPassword
        );

        await maintenancePage.OpenAccessRecordsAsync();

        // Act: pronalazimo stalnog testnog zaposlenog.
        await maintenancePage.SearchAccessRecordsEmployeeAsync(
            "QA",
            "QA Automation Employee"
        );

        // Assert: prikazani su podaci izabranog zaposlenog.
        await Expect(maintenancePage.SelectedEmployeeHeading)
            .ToBeVisibleAsync();

        await Expect(maintenancePage.AccessEmployeeInput)
            .ToHaveValueAsync("QA Automation Employee");

        await Expect(maintenancePage.SelectedEmployeeIdInput)
            .ToHaveValueAsync("QA0001");

        // Act: pokrećemo download.
        var download =
            await maintenancePage.DownloadPersonalDataAsync();

        // Assert: OrangeHRM je generisao očekivanu JSON datoteku.
        Assert.That(
            download.SuggestedFilename,
            Is.EqualTo("QA Automation Employee.json")
        );

        Assert.That(
            await download.FailureAsync(),
            Is.Null
        );
    }

    [Test]
    public async Task TC_MAINTENANCE_EMPLOYEE_001_PastEmployeeCanBePurged()
    {
        // Arrange: prijavljujemo administratora.
        var maintenancePage = await LoginAsync();
        var pimPage = new PimPage(Page);

        // Jedinstveni podaci sprečavaju sukob sa prethodnim pokretanjima.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..6]
            .ToUpperInvariant();

        var firstName = "QA";
        var middleName = "Purge";
        var lastName = $"Employee {uniqueCode}";
        var fullEmployeeName =
            $"{firstName} {middleName} {lastName}";

        var employeeId = $"P{uniqueCode}";

        // 1. Kreiramo namenskog testnog zaposlenog.
        await pimPage.OpenAsync();
        await pimPage.OpenAddEmployeeFormAsync();

        await pimPage.CreateEmployeeAsync(
            firstName,
            middleName,
            lastName,
            employeeId
        );

        await Expect(pimPage.PersonalDetailsHeading)
            .ToBeVisibleAsync();

        // 2. Prekidamo mu radni odnos da postane Past Employee.
        await pimPage.TerminateEmployeeAsync(
            DateTime.Today.ToString("yyyy-MM-dd"),
            "Other",
            "QA Maintenance purge test"
        );

        await Expect(pimPage.ActivateEmploymentButton)
            .ToBeVisibleAsync();

        // 3. Otvaramo Maintenance i potvrđujemo administratorski pristup.
        await maintenancePage.OpenAsync();

        await maintenancePage.ConfirmWithPasswordAsync(
            TestSettings.AdminPassword
        );

        await Expect(maintenancePage.PurgeEmployeeRecordsHeading)
            .ToBeVisibleAsync();

        // 4. Pronalazimo tačno određenog bivšeg zaposlenog.
        await maintenancePage.SearchPastEmployeeAsync(
            uniqueCode,
            fullEmployeeName
        );

        await Expect(maintenancePage.SelectedEmployeeHeading)
            .ToBeVisibleAsync();

        await Expect(maintenancePage.PastEmployeeInput)
            .ToHaveValueAsync(fullEmployeeName);

        await Expect(maintenancePage.SelectedEmployeeIdInput)
            .ToHaveValueAsync(employeeId);

        // 5. Trajno brišemo samo ovog jedinstvenog testnog zaposlenog.
        await maintenancePage.PurgeSelectedEmployeeAsync();

        // 6. Selected Employee odeljak više ne postoji.
        await Expect(maintenancePage.SelectedEmployeeHeading)
            .ToBeHiddenAsync();
    }

    [Test]
    public async Task TC_MAINTENANCE_CANDIDATE_001_CandidateCanBePurged()
    {
        // Arrange
        var maintenancePage = await LoginAsync();
        var recruitmentPage = new RecruitmentPage(Page);

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var vacancyName =
            $"QA Purge Vacancy {uniqueCode}";

        var firstName = "QA";
        var middleName = "Purge";
        var lastName = $"Candidate {uniqueCode}";

        var candidateName =
            $"{firstName} {middleName} {lastName}";

        var email =
            $"qa.purge.{uniqueCode.ToLowerInvariant()}@example.com";

        // 1. Kreiramo jedinstveni konkurs.
        await recruitmentPage.OpenVacanciesAsync();
        await recruitmentPage.OpenAddVacancyFormAsync();

        await recruitmentPage.CreateVacancyAsync(
            vacancyName,
            "QA Engineer",
            "QA Administrator",
            "1",
            "QA Maintenance candidate purge test"
        );

        await Expect(recruitmentPage.EditVacancyHeading)
            .ToBeVisibleAsync(new() { Timeout = 10000 });

        // 2. Kreiramo kandidata povezanog sa konkursom.
        await recruitmentPage.OpenCandidatesAsync();
        await recruitmentPage.OpenAddCandidateFormAsync();

        await recruitmentPage.CreateCandidateForVacancyAsync(
            firstName,
            middleName,
            lastName,
            email,
            vacancyName
        );

        // 3. Otvaramo Maintenance.
        await maintenancePage.OpenAsync();

        await maintenancePage.ConfirmWithPasswordAsync(
            TestSettings.AdminPassword
        );

        await maintenancePage.OpenCandidateRecordsAsync();

        // 4. Pretražujemo kandidate prema konkursu.
        await maintenancePage.SearchCandidatesByVacancyAsync(
            vacancyName,
            candidateName
        );

        await Expect(
            maintenancePage.CandidateRecordRow(candidateName)
        ).ToBeVisibleAsync();

        // 5. Trajno brišemo kandidata.
        await maintenancePage.PurgeAllCandidatesAsync(
            candidateName
        );

        await Expect(
            maintenancePage.CandidateRecordRow(candidateName)
        ).ToHaveCountAsync(0);

        // 6. Brišemo i namenski konkurs da test ne ostavlja podatke.
        await recruitmentPage.OpenVacanciesAsync();

        await recruitmentPage.DeleteVacancyAsync(
            vacancyName
        );

        await Expect(
            recruitmentPage.VacancyRow(vacancyName)
        ).ToHaveCountAsync(0);
    }

}
