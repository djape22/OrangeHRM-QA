using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za My Info modul ESS korisnika.
/// </summary>
public class MyInfoPage
{
    private readonly IPage _page;

    public MyInfoPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // My Info stavka u levom glavnom meniju.
    public ILocator MyInfoMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "My Info", Exact = true }
        );

    // Naslov početne My Info sekcije.
    public ILocator PersonalDetailsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Personal Details", Exact = true }
        );

    // Tri polja Employee Full Name sekcije.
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

    // Employee ID polje.
    public ILocator EmployeeIdInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Id" })
            .Locator("input");

    // Dugme za čuvanje Personal Details forme.
    public ILocator PersonalDetailsSaveButton =>
        _page.Locator("form")
            .GetByRole(
                AriaRole.Button,
                new() { Name = "Save", Exact = true }
            );

    // Naslov Attachments sekcije.
    public ILocator AttachmentsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Attachments", Exact = true }
        );

    // Validacione poruke za prazna obavezna polja.
    public ILocator RequiredMessages =>
        _page.GetByText(
            "Required",
            new() { Exact = true }
        );

    // Opcionо polje Other Id.
    public ILocator OtherIdInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Other Id" })
            .Locator("input");

    // Potvrda uspešne izmene podataka.
    public ILocator SuccessfullyUpdatedMessage =>
        _page.GetByText(
            "Successfully Updated",
            new() { Exact = true }
        );


    // Contact Details stavka iz levog My Info podmenija.
    public ILocator ContactDetailsLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Contact Details", Exact = true }
        );

    // Naslov Contact Details stranice.
    public ILocator ContactDetailsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Contact Details", Exact = true }
        );

    // Mobile polje u Telephone sekciji.
    public ILocator MobileInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Mobile" })
            .Locator("input");

    // Save dugme na Contact Details stranici.
    public ILocator ContactDetailsSaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Emergency Contacts stavka levog My Info podmenija.
    public ILocator EmergencyContactsLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Emergency Contacts", Exact = true }
        );

    // Naslov liste kontakata za hitne slučajeve.
    public ILocator AssignedEmergencyContactsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Assigned Emergency Contacts",
                Exact = true
            }
        );

    // Prvo Add dugme posle naslova pripada Emergency Contacts,
    // a ne Attachments sekciji.
    public ILocator AddEmergencyContactButton =>
        AssignedEmergencyContactsHeading.Locator(
            "xpath=following::button[contains(.,'Add')][1]"
        );

    // Naslov forme za kreiranje kontakta.
    public ILocator SaveEmergencyContactHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Save Emergency Contact", Exact = true }
        );

    // Validaciona poruka kada nije unet nijedan telefon.
    public ILocator PhoneRequiredMessage =>
        _page.GetByText(
            "At least one phone number is required",
            new() { Exact = true }
        );

    // Save dugme na Emergency Contact formi.
    public ILocator EmergencyContactSaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Cancel dugme na Emergency Contact formi.
    public ILocator EmergencyContactCancelButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Cancel", Exact = true }
        );

    // Polja Emergency Contact forme.
    public ILocator EmergencyContactNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    public ILocator RelationshipInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Relationship" })
            .Locator("input");

    public ILocator EmergencyMobileInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Mobile" })
            .Locator("input");

    // Toast poruke za uspešno kreiranje i brisanje.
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

    // Red konkretnog Emergency Contact-a.
    public ILocator EmergencyContactRow(string contactName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = contactName });

    // Korpa u redu konkretnog kontakta.
    public ILocator DeleteEmergencyContactButton(string contactName) =>
        EmergencyContactRow(contactName)
            .Locator("button:has(i.bi-trash)");

    // Potvrda brisanja u modalnom prozoru.
    public ILocator ConfirmDeleteButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Delete" }
        );

    // Dependents stavka levog My Info podmenija.
    public ILocator DependentsLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Dependents", Exact = true }
        );

    // Naslov tabele sa dodeljenim dependent zapisima.
    public ILocator AssignedDependentsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Assigned Dependents", Exact = true }
        );

    // Prvo Add dugme pripada Dependents sekciji,
    // a ne Attachments sekciji.
    public ILocator AddDependentButton =>
        AssignedDependentsHeading.Locator(
            "xpath=following::button[contains(.,'Add')][1]"
        );

    // Naslov forme za dodavanje dependent zapisa.
    public ILocator AddDependentHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Dependent", Exact = true }
        );

    // Save dugme na Add Dependent formi.
    public ILocator DependentSaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Cancel dugme na Add Dependent formi.
    public ILocator DependentCancelButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Cancel", Exact = true }
        );

    // Polje Name na Add Dependent formi.
    public ILocator DependentNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Name" })
            .Locator("input");

    // Relationship padajuća lista.
    public ILocator DependentRelationshipDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Relationship" })
            .Locator(".oxd-select-text");

    // Opciono Date of Birth polje.
    public ILocator DependentDateOfBirthInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Date of Birth" })
            .Locator("input");

    // Red konkretnog dependent zapisa.
    public ILocator DependentRow(string dependentName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = dependentName });

    // Korpa u redu konkretnog dependent zapisa.
    public ILocator DeleteDependentButton(string dependentName) =>
        DependentRow(dependentName)
            .Locator("button:has(i.bi-trash)");

    // Immigration stavka levog My Info podmenija.
    public ILocator ImmigrationLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Immigration", Exact = true }
        );

    // Naslov tabele sa immigration zapisima.
    public ILocator AssignedImmigrationRecordsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Assigned Immigration Records",
                Exact = true
            }
        );

    // Prvo Add dugme pripada Immigration sekciji.
    public ILocator AddImmigrationButton =>
        AssignedImmigrationRecordsHeading.Locator(
            "xpath=following::button[contains(.,'Add')][1]"
        );

    // Naslov forme.
    public ILocator AddImmigrationHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Immigration", Exact = true }
        );

    // Passport radio button.
    public ILocator PassportRadioButton =>
        _page.GetByRole(
            AriaRole.Radio,
            new() { Name = "Passport", Exact = true }
        );

    // Save i Cancel dugmad Immigration forme.
    public ILocator ImmigrationSaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    public ILocator ImmigrationCancelButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Cancel", Exact = true }
        );

    // Obavezno Number polje Immigration forme.
    public ILocator ImmigrationNumberInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Number" })
            .Locator("input");

    // Red Immigration tabele prema jedinstvenom broju dokumenta.
    public ILocator ImmigrationRow(string documentNumber) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = documentNumber });

    // Korpa u redu konkretnog dokumenta.
    public ILocator DeleteImmigrationButton(string documentNumber) =>
        ImmigrationRow(documentNumber)
            .Locator("button:has(i.bi-trash)");

    // Preostale stavke My Info podmenija.
    public ILocator JobLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Job", Exact = true }
        );

    public ILocator SalaryLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Salary", Exact = true }
        );

    public ILocator ReportToLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Report-to", Exact = true }
        );

    public ILocator QualificationsLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Qualifications", Exact = true }
        );

    public ILocator MembershipsLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Memberships", Exact = true }
        );

    // Naslovi pojedinačnih sekcija.
    public ILocator JobDetailsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Job Details", Exact = true }
        );

    public ILocator AssignedSalaryComponentsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Assigned Salary Components",
                Exact = true
            }
        );

    public ILocator ReportToHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Report to", Exact = true }
        );

    public ILocator QualificationsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Qualifications", Exact = true }
        );

    public ILocator AssignedMembershipsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Assigned Memberships", Exact = true }
        );

    #endregion

    #region Actions

    // Otvara My Info / Personal Details stranicu.
    public async Task OpenAsync()
    {
        await MyInfoMenu.ClickAsync();
    }

    // Briše obavezna polja simuliranjem stvarne tastature,
    // kako bi Vue forma registrovala promene.
    public async Task SaveWithoutRequiredNamesAsync()
    {
        await FirstNameInput.ClickAsync();
        await FirstNameInput.PressAsync("Control+A");
        await FirstNameInput.PressAsync("Backspace");
        await FirstNameInput.PressAsync("Tab");

        await LastNameInput.ClickAsync();
        await LastNameInput.PressAsync("Control+A");
        await LastNameInput.PressAsync("Backspace");
        await LastNameInput.PressAsync("Tab");

        await PersonalDetailsSaveButton.ClickAsync();
    }

    // Menja Other Id i čuva Personal Details formu.
    public async Task UpdateOtherIdAsync(string otherId)
    {
        await OtherIdInput.ClickAsync();
        await OtherIdInput.PressAsync("Control+A");
        await OtherIdInput.PressAsync("Backspace");

        if (!string.IsNullOrEmpty(otherId))
        {
            // Unos preko tastature pouzdano aktivira Vue događaje.
            await OtherIdInput.PressSequentiallyAsync(
                otherId,
                new() { Delay = 50 }
            );
        }

        // Blur omogućava formi da registruje novu vrednost.
        await OtherIdInput.PressAsync("Tab");

        await PersonalDetailsSaveButton.ClickAsync();

        await SuccessfullyUpdatedMessage.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Contact Details stranicu.
    public async Task OpenContactDetailsAsync()
    {
        await ContactDetailsLink.ClickAsync();

        await ContactDetailsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Menja Mobile broj i čuva Contact Details formu.
    public async Task UpdateMobileAsync(string mobile)
    {
        await MobileInput.ClickAsync();
        await MobileInput.PressAsync("Control+A");
        await MobileInput.PressAsync("Backspace");

        if (!string.IsNullOrEmpty(mobile))
        {
            await MobileInput.PressSequentiallyAsync(
                mobile,
                new() { Delay = 50 }
            );
        }

        await MobileInput.PressAsync("Tab");
        await ContactDetailsSaveButton.ClickAsync();

        await SuccessfullyUpdatedMessage.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Emergency Contacts stranicu.
    public async Task OpenEmergencyContactsAsync()
    {
        await EmergencyContactsLink.ClickAsync();

        await AssignedEmergencyContactsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Add Emergency Contact formu.
    public async Task OpenAddEmergencyContactFormAsync()
    {
        await AddEmergencyContactButton.ClickAsync();

        await SaveEmergencyContactHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava čuvanje prazne Emergency Contact forme.
    public async Task SaveEmptyEmergencyContactFormAsync()
    {
        await EmergencyContactSaveButton.ClickAsync();
    }

    // Kreira Emergency Contact sa minimalnim validnim podacima.
    public async Task CreateEmergencyContactAsync(
        string name,
        string relationship,
        string mobile)
    {
        await EmergencyContactNameInput.FillAsync(name);
        await RelationshipInput.FillAsync(relationship);
        await EmergencyMobileInput.FillAsync(mobile);

        await EmergencyContactSaveButton.ClickAsync();
    }

    // Briše Emergency Contact i čeka da njegov red nestane.
    public async Task DeleteEmergencyContactAsync(
        string contactName)
    {
        await DeleteEmergencyContactButton(contactName)
            .ClickAsync();

        await ConfirmDeleteButton.ClickAsync();

        await EmergencyContactRow(contactName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Dependents stranicu.
    public async Task OpenDependentsAsync()
    {
        await DependentsLink.ClickAsync();

        await AssignedDependentsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Add Dependent formu.
    public async Task OpenAddDependentFormAsync()
    {
        await AddDependentButton.ClickAsync();

        await AddDependentHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava čuvanje prazne Dependent forme.
    public async Task SaveEmptyDependentFormAsync()
    {
        await DependentSaveButton.ClickAsync();
    }

    // Kreira dependent zapis.
    public async Task CreateDependentAsync(
        string name,
        string relationship,
        string dateOfBirth)
    {
        await DependentNameInput.FillAsync(name);

        // Biramo odnos iz padajuće liste.
        await DependentRelationshipDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = relationship, Exact = true }
        ).ClickAsync();

        // Datum unosimo preko tastature da Vue registruje promenu.
        await DependentDateOfBirthInput.ClickAsync();
        await DependentDateOfBirthInput.PressAsync("Control+A");
        await DependentDateOfBirthInput.PressAsync("Backspace");

        await DependentDateOfBirthInput.PressSequentiallyAsync(
            dateOfBirth,
            new() { Delay = 50 }
        );

        await DependentDateOfBirthInput.PressAsync("Tab");
        await DependentSaveButton.ClickAsync();
    }

    // Briše dependent zapis i čeka da njegov red nestane.
    public async Task DeleteDependentAsync(string dependentName)
    {
        await DeleteDependentButton(dependentName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await DependentRow(dependentName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Immigration stranicu.
    public async Task OpenImmigrationAsync()
    {
        await ImmigrationLink.ClickAsync();

        await AssignedImmigrationRecordsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Add Immigration formu.
    public async Task OpenAddImmigrationFormAsync()
    {
        await AddImmigrationButton.ClickAsync();

        await AddImmigrationHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava čuvanje prazne Immigration forme.
    public async Task SaveEmptyImmigrationFormAsync()
    {
        await ImmigrationSaveButton.ClickAsync();
    }

    // Kreira minimalni Passport zapis.
    public async Task CreatePassportAsync(string documentNumber)
    {
        // Osiguravamo da je Passport izabran.
        if (!await PassportRadioButton.IsCheckedAsync())
        {
            await PassportRadioButton.ClickAsync();
        }

        await ImmigrationNumberInput.FillAsync(documentNumber);
        await ImmigrationSaveButton.ClickAsync();
    }

    // Briše Immigration zapis i čeka da njegov red nestane.
    public async Task DeleteImmigrationAsync(string documentNumber)
    {
        await DeleteImmigrationButton(documentNumber).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await ImmigrationRow(documentNumber).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Job Details sekciju.
    public async Task OpenJobAsync()
    {
        await JobLink.ClickAsync();
        await JobDetailsHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    // Otvara Salary sekciju.
    public async Task OpenSalaryAsync()
    {
        await SalaryLink.ClickAsync();
        await AssignedSalaryComponentsHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    // Otvara Report-to sekciju.
    public async Task OpenReportToAsync()
    {
        await ReportToLink.ClickAsync();
        await ReportToHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    // Otvara Qualifications sekciju.
    public async Task OpenQualificationsAsync()
    {
        await QualificationsLink.ClickAsync();
        await QualificationsHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    // Otvara Memberships sekciju.
    public async Task OpenMembershipsAsync()
    {
        await MembershipsLink.ClickAsync();
        await AssignedMembershipsHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    #endregion
}