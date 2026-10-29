using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class MyInfoTests : PageTest
{
    // Prijavljuje ESS korisnika i otvara njegov My Info profil.
    private async Task<MyInfoPage> LoginAndOpenMyInfoAsync()
    {
        var loginPage = new LoginPage(Page);
        var myInfoPage = new MyInfoPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.EssUsername,
            TestSettings.EssPassword
        );

        await myInfoPage.OpenAsync();

        return myInfoPage;
    }
    /*Metode smo dodali da grupišemo više koraka u jednu jasnu i ponovljivu akciju.
      - CreateEmergencyContactAsync() — popunjava Name, Relationship i Mobile, pa klikće Save.
      - DeleteEmergencyContactAsync() — klikće kantu, potvrđuje brisanje i čeka da red nestane.
      - CleanupEmergencyContactAsync() — bezbednosna metoda; ako test padne nakon kreiranja,
        u finally bloku pronalazi i briše zaostali testni kontakt.*/
    // Uklanja testni Emergency Contact ako test padne.
    private async Task CleanupEmergencyContactAsync(
        MyInfoPage myInfoPage,
        string contactName)
    {
        await myInfoPage.OpenAsync();
        await myInfoPage.OpenEmergencyContactsAsync();

        var contactRow =
            myInfoPage.EmergencyContactRow(contactName);

        try
        {
            await contactRow.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            return;
        }

        await myInfoPage.DeleteEmergencyContactAsync(contactName);
    }

    // Uklanja testni dependent zapis ako test padne.
    private async Task CleanupDependentAsync(
        MyInfoPage myInfoPage,
        string dependentName)
    {
        await myInfoPage.OpenAsync();
        await myInfoPage.OpenDependentsAsync();

        var dependentRow =
            myInfoPage.DependentRow(dependentName);

        try
        {
            await dependentRow.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            return;
        }

        await myInfoPage.DeleteDependentAsync(dependentName);
    }

    // Uklanja testni Immigration zapis ako test padne.
    private async Task CleanupImmigrationAsync(
        MyInfoPage myInfoPage,
        string documentNumber)
    {
        await myInfoPage.OpenAsync();
        await myInfoPage.OpenImmigrationAsync();

        var immigrationRow =
            myInfoPage.ImmigrationRow(documentNumber);

        try
        {
            await immigrationRow.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            return;
        }

        await myInfoPage.DeleteImmigrationAsync(documentNumber);
    }

    [Test]
    public async Task
    TC_MYINFO_SMOKE_001_ESSCanOpenPersonalDetails()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        // Proveravamo da je otvorena Personal Details stranica.
        await Expect(myInfoPage.PersonalDetailsHeading)
            .ToBeVisibleAsync();

        // Proveravamo osnovna polja profila zaposlenog.
        await Expect(myInfoPage.FirstNameInput)
            .ToBeVisibleAsync();

        await Expect(myInfoPage.MiddleNameInput)
            .ToBeVisibleAsync();

        await Expect(myInfoPage.LastNameInput)
            .ToBeVisibleAsync();

        await Expect(myInfoPage.EmployeeIdInput)
            .ToBeVisibleAsync();

        // Proveravamo da je dostupna Attachments sekcija.
        await Expect(myInfoPage.AttachmentsHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
TC_MYINFO_VALIDATION_001_FirstAndLastNameAreRequired()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        // Čuvamo originalne vrednosti radi provere
        // da nevalidan unos nije promenio podatke u bazi.
        var originalFirstName =
            await myInfoPage.FirstNameInput.InputValueAsync();

        var originalLastName =
            await myInfoPage.LastNameInput.InputValueAsync();

        // Pokušavamo čuvanje bez obaveznih imena.
        await myInfoPage.SaveWithoutRequiredNamesAsync();

        // First Name i Last Name moraju prikazati Required.
        await Expect(myInfoPage.RequiredMessages)
            .ToHaveCountAsync(2);

        // Nevalidna forma ostaje na istoj stranici.
        await Expect(myInfoPage.PersonalDetailsHeading)
            .ToBeVisibleAsync();

        // Osvežavanjem ponovo učitavamo podatke iz baze.
        await Page.ReloadAsync();

        // Originalne vrednosti potvrđuju da forma nije sačuvana.
        await Expect(myInfoPage.FirstNameInput)
            .ToHaveValueAsync(originalFirstName);

        await Expect(myInfoPage.LastNameInput)
            .ToHaveValueAsync(originalLastName);
    }

    [Test]
    public async Task
TC_MYINFO_UPDATE_001_OtherIdChangeIsPersisted()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        // Čuvamo početnu vrednost da bismo je vratili u finally bloku.
        var originalOtherId =
            await myInfoPage.OtherIdInput.InputValueAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var updatedOtherId =
            $"QA-{uniqueCode}";

        try
        {
            // Menjamo Other Id.
            await myInfoPage.UpdateOtherIdAsync(updatedOtherId);

            await Expect(myInfoPage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            // Ponovo učitavamo podatke iz baze.
            await Page.ReloadAsync();

            // Vrednost posle Reload-a potvrđuje persistence.
            await Expect(myInfoPage.OtherIdInput)
                .ToHaveValueAsync(updatedOtherId);
        }
        //vraćanje originalne vrednosti kroz finally
        finally
        {
            // Bez obzira na PASS ili FAIL, vraćamo početno stanje.
            await myInfoPage.OpenAsync();

            await myInfoPage.PersonalDetailsHeading.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 10000
                }
            );

            await myInfoPage.UpdateOtherIdAsync(originalOtherId);

            // Proveravamo da je početna vrednost vraćena.
            await Page.ReloadAsync();

            await Expect(myInfoPage.OtherIdInput)
                .ToHaveValueAsync(originalOtherId);
        }
    }

    [Test]
    public async Task
TC_MYINFO_CONTACT_001_MobileChangeIsPersisted()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        await myInfoPage.OpenContactDetailsAsync();

        // Čuvamo početni broj telefona.
        var originalMobile =
            await myInfoPage.MobileInput.InputValueAsync();

        var updatedMobile = "0601234567";

        try
        {
            // Menjamo broj telefona.
            await myInfoPage.UpdateMobileAsync(updatedMobile);

            await Expect(myInfoPage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            // Reload potvrđuje da je broj sačuvan u bazi.
            await Page.ReloadAsync();

            await Expect(myInfoPage.MobileInput)
                .ToHaveValueAsync(updatedMobile);
        }
        finally
        {
            // Test se već nalazi na Contact Details stranici,
            // zato nije potrebna ponovna navigacija.

            // Vraćamo originalnu vrednost broja telefona.
            await myInfoPage.UpdateMobileAsync(originalMobile);

            await Expect(myInfoPage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            // Reload potvrđuje da je originalna vrednost
            // ponovo sačuvana u bazi.
            await Page.ReloadAsync();

            await Expect(myInfoPage.MobileInput)
                .ToHaveValueAsync(originalMobile);
        }
    }

    [Test]
    public async Task
TC_MYINFO_EMERGENCY_VALIDATION_001_RequiredFieldsAreDisplayed()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        await myInfoPage.OpenEmergencyContactsAsync();
        await myInfoPage.OpenAddEmergencyContactFormAsync();

        // Pokušavamo čuvanje potpuno prazne forme.
        await myInfoPage.SaveEmptyEmergencyContactFormAsync();

        // Name i Relationship prikazuju Required.
        await Expect(myInfoPage.RequiredMessages)
            .ToHaveCountAsync(2);

        // Mora biti unet najmanje jedan broj telefona.
        await Expect(myInfoPage.PhoneRequiredMessage)
            .ToBeVisibleAsync();

        // Nevalidna forma mora ostati otvorena.
        await Expect(myInfoPage.SaveEmergencyContactHeading)
            .ToBeVisibleAsync();

        // Zatvaramo formu bez čuvanja podataka.
        await myInfoPage.EmergencyContactCancelButton.ClickAsync();

        await Expect(myInfoPage.SaveEmergencyContactHeading)
            .ToBeHiddenAsync();
    }

    [Test]
    public async Task
 TC_MYINFO_EMERGENCY_001_CreateAndDeleteEmergencyContact()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var contactName =
            $"QA Contact {uniqueCode}";

        var relationship = "Test Contact";
        var mobile = "0601234567";

        var contactCreated = false;

        try
        {
            await myInfoPage.OpenEmergencyContactsAsync();
            await myInfoPage.OpenAddEmergencyContactFormAsync();

            // Kreiramo kontakt sa minimalnim obaveznim podacima.
            await myInfoPage.CreateEmergencyContactAsync(
                contactName,
                relationship,
                mobile
            );

            contactCreated = true;

            await Expect(myInfoPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            var contactRow =
                myInfoPage.EmergencyContactRow(contactName);

            // Proveravamo sve sačuvane podatke u tabeli.
            await Expect(contactRow)
                .ToBeVisibleAsync();

            await Expect(contactRow)
                .ToContainTextAsync(relationship);

            await Expect(contactRow)
                .ToContainTextAsync(mobile);

            // Brišemo privremeni kontakt.
            await myInfoPage.DeleteEmergencyContactAsync(
                contactName
            );

            contactCreated = false;

            await Expect(myInfoPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(contactRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Ako test padne posle kreiranja, kontakt se ipak briše.
            if (contactCreated)
            {
                await CleanupEmergencyContactAsync(
                    myInfoPage,
                    contactName
                );
            }
        }
    }

    [Test]
    public async Task
TC_MYINFO_DEPENDENT_VALIDATION_001_RequiredFieldsAreDisplayed()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        await myInfoPage.OpenDependentsAsync();
        await myInfoPage.OpenAddDependentFormAsync();

        // Pokušavamo čuvanje potpuno prazne forme.
        await myInfoPage.SaveEmptyDependentFormAsync();

        // Name i Relationship moraju prikazati Required.
        await Expect(myInfoPage.RequiredMessages)
            .ToHaveCountAsync(2);

        // Nevalidna forma mora ostati otvorena.
        await Expect(myInfoPage.AddDependentHeading)
            .ToBeVisibleAsync();

        // Cancel zatvara formu bez kreiranja zapisa.
        await myInfoPage.DependentCancelButton.ClickAsync();

        await Expect(myInfoPage.AddDependentHeading)
            .ToBeHiddenAsync();

        await Expect(myInfoPage.AssignedDependentsHeading)
            .ToBeVisibleAsync();
    }


    [Test]
    public async Task
TC_MYINFO_DEPENDENT_001_CreateAndDeleteDependent()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var dependentName =
            $"QA Dependent {uniqueCode}";

        var relationship = "Child";
        var dateOfBirth = "2015-05-10";

        var dependentCreated = false;

        try
        {
            await myInfoPage.OpenDependentsAsync();
            await myInfoPage.OpenAddDependentFormAsync();

            // Kreiramo privremeni dependent zapis.
            await myInfoPage.CreateDependentAsync(
                dependentName,
                relationship,
                dateOfBirth
            );

            dependentCreated = true;

            await Expect(myInfoPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            var dependentRow =
                myInfoPage.DependentRow(dependentName);

            // Proveravamo sačuvane podatke u tabeli.
            await Expect(dependentRow)
                .ToBeVisibleAsync();

            await Expect(dependentRow)
                .ToContainTextAsync(relationship);

            await Expect(dependentRow)
                .ToContainTextAsync(dateOfBirth);

            // Brišemo privremeni zapis.
            await myInfoPage.DeleteDependentAsync(dependentName);

            dependentCreated = false;

            await Expect(myInfoPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(dependentRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            if (dependentCreated)
            {
                await CleanupDependentAsync(
                    myInfoPage,
                    dependentName
                );
            }
        }
    }

    [Test]
    public async Task
TC_MYINFO_IMMIGRATION_VALIDATION_001_NumberIsRequired()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        await myInfoPage.OpenImmigrationAsync();
        await myInfoPage.OpenAddImmigrationFormAsync();

        // Passport mora biti podrazumevano izabran.
        await Expect(myInfoPage.PassportRadioButton)
            .ToBeCheckedAsync();

        // Pokušavamo čuvanje bez broja dokumenta.
        await myInfoPage.SaveEmptyImmigrationFormAsync();

        // Samo Number mora prikazati Required.
        await Expect(myInfoPage.RequiredMessages)
            .ToHaveCountAsync(1);

        // Passport ostaje izabran i posle neuspešnog Save-a.
        await Expect(myInfoPage.PassportRadioButton)
            .ToBeCheckedAsync();

        // Nevalidna forma ostaje otvorena.
        await Expect(myInfoPage.AddImmigrationHeading)
            .ToBeVisibleAsync();

        // Zatvaramo formu bez kreiranja zapisa.
        await myInfoPage.ImmigrationCancelButton.ClickAsync();

        await Expect(myInfoPage.AddImmigrationHeading)
            .ToBeHiddenAsync();

        await Expect(myInfoPage.AssignedImmigrationRecordsHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
TC_MYINFO_IMMIGRATION_001_CreateAndDeletePassport()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var documentNumber =
            $"QA-{uniqueCode}";

        var documentCreated = false;

        try
        {
            await myInfoPage.OpenImmigrationAsync();
            await myInfoPage.OpenAddImmigrationFormAsync();

            // Kreiramo minimalni Passport zapis.
            await myInfoPage.CreatePassportAsync(documentNumber);

            documentCreated = true;

            await Expect(myInfoPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            var immigrationRow =
                myInfoPage.ImmigrationRow(documentNumber);

            // Proveravamo da je dokument prikazan u tabeli.
            await Expect(immigrationRow)
                .ToBeVisibleAsync();

            await Expect(immigrationRow)
                .ToContainTextAsync("Passport");

            await Expect(immigrationRow)
                .ToContainTextAsync(documentNumber);

            // Brišemo privremeni dokument.
            await myInfoPage.DeleteImmigrationAsync(documentNumber);

            documentCreated = false;

            await Expect(myInfoPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(immigrationRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            if (documentCreated)
            {
                await CleanupImmigrationAsync(
                    myInfoPage,
                    documentNumber
                );
            }
        }
    }

    [Test]
    public async Task
TC_MYINFO_NAVIGATION_001_ESSCanOpenReadOnlySections()
    {
        var myInfoPage =
            await LoginAndOpenMyInfoAsync();

        // Job Details
        await myInfoPage.OpenJobAsync();

        await Expect(myInfoPage.JobDetailsHeading)
            .ToBeVisibleAsync();

        // Salary
        await myInfoPage.OpenSalaryAsync();

        await Expect(myInfoPage.AssignedSalaryComponentsHeading)
            .ToBeVisibleAsync();

        // Report-to
        await myInfoPage.OpenReportToAsync();

        await Expect(myInfoPage.ReportToHeading)
            .ToBeVisibleAsync();

        // Qualifications
        await myInfoPage.OpenQualificationsAsync();

        await Expect(myInfoPage.QualificationsHeading)
            .ToBeVisibleAsync();

        // Memberships
        await myInfoPage.OpenMembershipsAsync();

        await Expect(myInfoPage.AssignedMembershipsHeading)
            .ToBeVisibleAsync();
    }

}