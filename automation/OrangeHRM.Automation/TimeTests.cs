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
}