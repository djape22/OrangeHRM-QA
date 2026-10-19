using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class TimeTests : PageTest
{
    // Prijavljuje administratora i priprema Time Page Object.
    private async Task<TimePage> LoginAsync()
    {
        var loginPage = new LoginPage(Page);
        var timePage = new TimePage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        return timePage;
    }

    // Bezbedno uklanja kupca ako test padne nakon njegovog kreiranja.
    private async Task CleanupCustomerAsync(
        TimePage timePage,
        string customerName)
    {
        await timePage.OpenCustomersAsync();

        try
        {
            // Čekamo da se red kupca pojavi u tabeli.
            await timePage.CustomerRow(customerName)
                .WaitForAsync(
                    new()
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = 10000
                    }
                );
        }
        catch (System.TimeoutException)
        {
            // Kupac ne postoji, pa cleanup nije potreban.
            return;
        }

        await timePage.DeleteCustomerAsync(customerName);
    }

    // Bezbedno uklanja projekat ako test padne nakon kreiranja.
    private async Task CleanupProjectAsync(
        TimePage timePage,
        string projectName)
    {
        await timePage.OpenProjectsAsync();

        try
        {
            await timePage.ProjectRow(projectName)
                .WaitForAsync(
                    new()
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = 10000
                    }
                );
        }
        catch (System.TimeoutException)
        {
            // Projekat ne postoji, pa cleanup nije potreban.
            return;
        }

        await timePage.DeleteProjectAsync(projectName);
    }

    [Test]
    public async Task TC_TIME_SMOKE_001_AdminCanOpenEmployeeTimesheets()
    {
        var timePage = await LoginAsync();

        // Otvaramo Time modul.
        await timePage.OpenAsync();

        // Expected result:
        // administrator vidi Employee Timesheets početnu stranicu.
        await Expect(timePage.SelectEmployeeHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_CUSTOMER_VALIDATION_001_NameIsRequired()
    {
        var timePage = await LoginAsync();

        // Otvaramo Customers i Add Customer formu.
        await timePage.OpenCustomersAsync();

        await Expect(timePage.CustomersHeading)
            .ToBeVisibleAsync();

        await timePage.OpenAddCustomerFormAsync();

        await Expect(timePage.AddCustomerHeading)
            .ToBeVisibleAsync();

        // Negative test:
        // pokušavamo da sačuvamo formu bez obaveznog imena.
        await timePage.SaveEmptyCustomerFormAsync();

        // Expected result:
        // sistem prikazuje validacionu poruku Required.
        await Expect(timePage.RequiredMessage)
            .ToBeVisibleAsync();

        // Forma mora ostati otvorena jer podaci nisu validni.
        await Expect(timePage.AddCustomerHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_CUSTOMER_001_CreateAndDeleteCustomer()
    {
        var timePage = await LoginAsync();

        // Jedinstveni kod sprečava konflikt sa ranijim testnim podacima.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var customerName = $"QA Customer {uniqueCode}";
        var description = "Customer created by automated QA test";

        // Flag prati da li je test kreirao podatak koji treba očistiti.
        var customerCreated = false;

        try
        {
            await timePage.OpenCustomersAsync();

            await Expect(timePage.CustomersHeading)
                .ToBeVisibleAsync();

            await timePage.OpenAddCustomerFormAsync();

            // Kreiramo privremenog testnog kupca.
            await timePage.CreateCustomerAsync(
                customerName,
                description
            );

            customerCreated = true;

            // Proveravamo uspešno čuvanje.
            await Expect(timePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // Proveravamo da se kupac nalazi u tabeli.
            await Expect(timePage.CustomerRow(customerName))
                .ToBeVisibleAsync();

            // Brišemo privremenog kupca.
            await timePage.DeleteCustomerAsync(customerName);

            customerCreated = false;

            // Proveravamo uspešno brisanje.
            await Expect(timePage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(timePage.CustomerRow(customerName))
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Teardown/cleanup se izvršava i kada test padne.
            if (customerCreated)
            {
                await CleanupCustomerAsync(
                    timePage,
                    customerName
                );
            }
        }
    }

    [Test]
    public async Task TC_TIME_PROJECT_VALIDATION_001_RequiredFields()
    {
        var timePage = await LoginAsync();

        // Otvaramo Projects stranicu i Add Project formu.
        await timePage.OpenProjectsAsync();

        await Expect(timePage.ProjectsHeading)
            .ToBeVisibleAsync();

        await timePage.OpenAddProjectFormAsync();

        await Expect(timePage.AddProjectHeading)
            .ToBeVisibleAsync();

        // Negative test:
        // pokušavamo da sačuvamo potpuno praznu formu.
        await timePage.SaveEmptyProjectFormAsync();

        // Expected result:
        // Name i Customer Name prikazuju po jednu Required poruku.
        await Expect(timePage.RequiredMessage)
            .ToHaveCountAsync(2);

        // Forma ostaje otvorena jer validacija nije prošla.
        await Expect(timePage.AddProjectHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_PROJECT_001_CreateAndDeleteProject()
    {
        var timePage = await LoginAsync();

        // Jedinstveni kod sprečava konflikt sa postojećim podacima.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var customerName = $"QA Customer {uniqueCode}";
        var projectName = $"QA Project {uniqueCode}";

        var customerCreated = false;
        var projectCreated = false;

        try
        {
            // PRECONDITION:
            // projekat mora biti povezan sa postojećim kupcem.
            await timePage.OpenCustomersAsync();
            await timePage.OpenAddCustomerFormAsync();

            await timePage.CreateCustomerAsync(
                customerName,
                "Temporary customer for automated project test"
            );

            customerCreated = true;

            await Expect(timePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            await Expect(timePage.CustomerRow(customerName))
                .ToBeVisibleAsync();

            // Kreiramo projekat povezan sa privremenim kupcem.
            await timePage.OpenProjectsAsync();
            await timePage.OpenAddProjectFormAsync();

            await timePage.CreateProjectAsync(
                projectName,
                customerName,
                "Project created by automated QA test"
            );

            projectCreated = true;

            await Expect(timePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // Ponovo otvaramo listu radi provere perzistencije.
            // Persistence znači da je zapis stvarno sačuvan u sistemu.
            await timePage.OpenProjectsAsync();

            await Expect(timePage.ProjectRow(projectName))
                .ToBeVisibleAsync();

            // Prvo brišemo projekat jer on zavisi od kupca.
            await timePage.DeleteProjectAsync(projectName);

            projectCreated = false;

            await Expect(timePage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(timePage.ProjectRow(projectName))
                .ToHaveCountAsync(0);

            // Tek nakon projekta brišemo njegovog kupca.
            await timePage.OpenCustomersAsync();
            await timePage.DeleteCustomerAsync(customerName);

            customerCreated = false;

            await Expect(timePage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(timePage.CustomerRow(customerName))
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Cleanup poštuje dependency order:
            // prvo projekat, zatim kupac.
            try
            {
                if (projectCreated)
                {
                    await CleanupProjectAsync(
                        timePage,
                        projectName
                    );
                }
            }
            finally
            {
                if (customerCreated)
                {
                    await CleanupCustomerAsync(
                        timePage,
                        customerName
                    );
                }
            }
        }
    }

    [Test]
    public async Task TC_TIME_PROJECT_ACTIVITY_001_ProjectContainsActivity()
    {
        var timePage = await LoginAsync();

        // Otvaramo trajni projekat iz testnih preduslova.
        await timePage.OpenProjectDetailsAsync(
            TestSettings.TestProjectName
        );

        await Expect(timePage.EditProjectHeading)
            .ToBeVisibleAsync();

        // Proveravamo da projekat pripada očekivanom kupcu.
        await Expect(timePage.ProjectCustomerNameInput)
            .ToHaveValueAsync(TestSettings.TestCustomerName);

        // Proveravamo project hierarchy:
        // Customer → Project → Activity.
        await Expect(
            timePage.ProjectActivityRow(
                TestSettings.TestProjectActivity
            )
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_TIMESHEET_001_ApprovedWeeklyTimesheetIsSaved()
    {
        var timePage = await LoginAsync();

        // Otvaramo timesheet stalnog testnog zaposlenog.
        await timePage.OpenEmployeeTimesheetAsync(
            TestSettings.TestEmployeeName
        );

        await Expect(timePage.EmployeeTimesheetHeading)
            .ToBeVisibleAsync();

        // OrangeHRM prvo otvara tekuću nedelju.
        // Naš odobreni timesheet nalazi se u prethodnoj nedelji.
        var expectedPeriod = "2026-10-05 to 2026-10-11";

        // Prvi korak: iz tekuće nedelje prelazimo na prethodnu.
        await timePage.OpenPreviousTimesheetPeriodAsync();

        await Expect(timePage.TimesheetPeriodInput)
            .ToHaveValueAsync(
                "2026-10-12 to 2026-10-18",
                new() { Timeout = 10000 }
            );

        // Drugi korak: otvaramo nedelju sa odobrenim timesheetom.
        await timePage.OpenPreviousTimesheetPeriodAsync();

        await Expect(timePage.TimesheetPeriodInput)
            .ToHaveValueAsync(
                expectedPeriod,
                new() { Timeout = 10000 }
            );

        // Proveravamo ukupan broj sačuvanih sati.
        await Expect(timePage.TimesheetTotal("40:00"))
            .ToBeVisibleAsync();

        // Proveravamo audit trail odobravanja.
        var approvedAction = timePage.TimesheetActionRow(
            "Approved",
            "QA weekly timesheet approved"
        );

        await Expect(approvedAction)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_REPORT_001_AdminCanViewProjectReport()
    {
        var timePage = await LoginAsync();

        // OrangeHRM u autocomplete listi prikazuje:
        // Customer Name - Project Name.
        var fullProjectName =
            $"{TestSettings.TestCustomerName} - " +
            $"{TestSettings.TestProjectName}";

        await timePage.OpenProjectReportAsync(
        TestSettings.TestProjectName
        );

        // Proveravamo da je izabrani projekat ostao prikazan.
        await Expect(timePage.ProjectReportNameInput)
            .ToHaveValueAsync(fullProjectName);

        // Proveravamo da izveštaj sadrži očekivanu aktivnost.
        await Expect(
            timePage.ProjectReportActivity(
                TestSettings.TestProjectActivity
            )
        ).ToBeVisibleAsync();

        // Proveravamo ukupan broj sati za rezultat izveštaja.
        await Expect(
            timePage.ProjectReportTotalDuration("40.00")
        ).ToBeVisibleAsync();

        // Proveravamo ukupan zbir Project Report-a.
        await Expect(
            timePage.ProjectReportTotalDuration("40.00")
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_ATTENDANCE_SMOKE_001_AdminCanOpenEmployeeRecords()
    {
        var timePage = await LoginAsync();

        // Otvaramo evidenciju prisustva zaposlenih.
        await timePage.OpenEmployeeAttendanceRecordsAsync();

        // Proveravamo da je otvorena očekivana stranica.
        await Expect(timePage.EmployeeAttendanceRecordsHeading)
            .ToBeVisibleAsync();

        // Datum mora biti automatski popunjen u ISO formatu.
        await Expect(timePage.AttendanceDateInput)
            .ToHaveValueAsync(
                new System.Text.RegularExpressions.Regex(
                    @"^\d{4}-\d{2}-\d{2}$"
                )
            );

        // Administrator mora imati dostupnu akciju View.
        await Expect(timePage.AttendanceViewButton)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_ATTENDANCE_VALIDATION_001_DateIsRequired()
    {
        var timePage = await LoginAsync();

        // Otvaramo Employee Attendance Records.
        await timePage.OpenEmployeeAttendanceRecordsAsync();

        await Expect(timePage.EmployeeAttendanceRecordsHeading)
            .ToBeVisibleAsync();

        // Brišemo podrazumevani datum i pokušavamo pregled.
        await timePage.ViewAttendanceWithoutDateAsync();

        // Expected result:
        // sistem sprečava pretragu bez obaveznog datuma.
        await Expect(timePage.AttendanceDateRequiredMessage)
            .ToBeVisibleAsync();

        // Polje mora ostati prazno nakon neuspešne validacije.
        await Expect(timePage.AttendanceDateInput)
            .ToHaveValueAsync("");

        // Korisnik ostaje na istoj stranici.
        await Expect(timePage.EmployeeAttendanceRecordsHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_REPORT_002_AdminCanViewApprovedEmployeeReport()
    {
        var timePage = await LoginAsync();

        // Generišemo izveštaj odobrenih sati testnog zaposlenog.
        await timePage.OpenApprovedEmployeeReportAsync(
            TestSettings.TestEmployeeName
        );

        await Expect(timePage.EmployeeReportHeading)
            .ToBeVisibleAsync();

        // Proveravamo da je izabran odgovarajući zaposleni.
        await Expect(timePage.EmployeeReportEmployeeNameInput)
            .ToHaveValueAsync(TestSettings.TestEmployeeName);

        // Proveravamo da je filter odobrenih timesheet-a uključen.
        await Expect(timePage.ApprovedTimesheetsOnlyCheckbox)
            .ToBeCheckedAsync();

        // Proveravamo projekat i aktivnost iz timesheet-a.
        await Expect(
            timePage.EmployeeReportProject(
                TestSettings.TestProjectName
            )
        ).ToBeVisibleAsync();

        await Expect(
            timePage.EmployeeReportActivity(
                TestSettings.TestProjectActivity
            )
        ).ToBeVisibleAsync();

        // Proveravamo ukupno 40 odobrenih sati.
        await Expect(
            timePage.EmployeeReportTotalDuration("40.00")
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_REPORT_003_AdminCanViewAttendanceSummary()
    {
        var timePage = await LoginAsync();

        await timePage.OpenAttendanceSummaryAsync(
            TestSettings.TestEmployeeName,
            "2026-01-01",
            "2026-12-31"
        );

        // Proveravamo da je otvoren pravi izveštaj.
        await Expect(timePage.AttendanceSummaryHeading)
            .ToBeVisibleAsync();

        // Proveravamo da je zaposleni ostao izabran.
        await Expect(timePage.AttendanceSummaryEmployeeInput)
            .ToHaveValueAsync(TestSettings.TestEmployeeName);

        // Nema Attendance zapisa, pa očekujemo zbir 0.00 sati.
        await Expect(
            timePage.AttendanceSummaryHours("0.00")
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_TIME_ATTENDANCE_003_AdminCanPunchInAndOut()
    {
        var timePage = await LoginAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var punchInNote = $"QA punch in {uniqueCode}";
        var punchOutNote = $"QA punch out cleanup {uniqueCode}";

        var punchedIn = false;

        try
        {
            await timePage.OpenPunchInOutAsync();

            // Preduslov: administrator nema otvorenu smenu.
            await Expect(timePage.PunchInHeading)
                .ToBeVisibleAsync();

            // Započinjemo smenu.
            await timePage.PunchInAsync(punchInNote);
            punchedIn = true;

            await Expect(timePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // Punch Out forma potvrđuje da je smena otvorena.
            await Expect(timePage.PunchOutHeading)
                .ToBeVisibleAsync();

            // Završavamo smenu i vraćamo početno stanje.
            await timePage.PunchOutAsync(punchOutNote);
            punchedIn = false;

            await Expect(timePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            await Expect(timePage.PunchInHeading)
                .ToBeVisibleAsync();
        }
        finally
        {
            // Ako test padne posle Punch In koraka,
            // zatvaramo smenu da ne pokvarimo naredna izvršavanja.
            if (punchedIn)
            {
                await timePage.OpenPunchInOutAsync();

                if (await timePage.PunchOutHeading.IsVisibleAsync())
                {
                    await timePage.PunchOutAsync(punchOutNote);
                }
            }
        }
    }

    [Test]
    public async Task TC_TIME_ATTENDANCE_004_AdminCanViewAttendanceConfiguration()
    {
        var timePage = await LoginAsync();

        await timePage.OpenAttendanceConfigurationAsync();

        // Proveravamo da je otvorena odgovarajuća stranica.
        await Expect(timePage.AttendanceConfigurationHeading)
            .ToBeVisibleAsync();

        // Proveravamo sve tri poslovne dozvole.
        await Expect(timePage.ChangeCurrentTimeOption)
            .ToBeVisibleAsync();

        await Expect(timePage.EditOwnAttendanceOption)
            .ToBeVisibleAsync();

        await Expect(timePage.ManageSubordinateAttendanceOption)
            .ToBeVisibleAsync();

        // Svaka dozvola mora imati odgovarajući checkbox/switch.
        await Expect(timePage.AttendanceConfigurationCheckboxes)
            .ToHaveCountAsync(3);

        // Koristimo postojeći SaveButton lokator.
        await Expect(timePage.SaveButton)
            .ToBeVisibleAsync();
    }

}