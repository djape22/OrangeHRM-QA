using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;



/// <summary>
/// Page Object Model za PIM modul.
/// Sadrži lokatore i akcije nad evidencijom zaposlenih.
/// </summary>
public class PimPage
{
    private readonly IPage _page;

    public PimPage(IPage page)
    {
        _page = page;
    }

    #region Locators

    public ILocator PimMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "PIM", Exact = true }
        );

    public ILocator EmployeeInformationHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Employee Information" }
        );

    public ILocator EmployeeNameInput =>
        _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Employee Name" })
        .Locator("input");

    public ILocator SearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true}
        );

    public ILocator EmployeeIdInput =>
    _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Employee Id" })
        .Locator("input");

    public ILocator EmployeeRowById(string employeeId) =>
    _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = employeeId });

    public ILocator ResetButton =>
    _page.GetByRole(
        AriaRole.Button,
        new() { Name = "Reset", Exact = true }
    );

    public ILocator EmploymentStatusDropdown =>
    _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Employment Status" })
        .Locator(".oxd-select-text");

    public ILocator IncludeDropdown =>
    _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Include" })
        .Locator(".oxd-select-text");

    public ILocator SupervisorNameInput =>
    _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Supervisor Name" })
        .Locator("input");

    public ILocator JobTitleDropdown =>
    _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Job Title" })
        .Locator(".oxd-select-text");

    public ILocator SubUnitDropdown =>
    _page.Locator(".oxd-input-group")
        .Filter(new() { HasText = "Sub Unit" })
        .Locator(".oxd-select-text");

    public ILocator AddEmployeeLink =>
    _page.GetByRole(
        AriaRole.Link,
        new() { Name = "Add Employee", Exact = true }
    );

    public ILocator AddEmployeeHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Add Employee", Exact = true }
        );

    public ILocator FirstNameInput =>
        _page.GetByPlaceholder("First Name");

    public ILocator MiddleNameInput =>
    _page.GetByPlaceholder("Middle Name");

    public ILocator LastNameInput =>
        _page.GetByPlaceholder("Last Name");

    public ILocator SaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    public ILocator PersonalDetailsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Personal Details", Exact = true }
        );

    public ILocator DeleteButtonForEmployeeById(string employeeId) =>
    EmployeeRowById(employeeId)
        .Locator("button:has(i.bi-trash)");

    public ILocator ConfirmDeleteButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Delete" }
        );

    public ILocator PersonalDetailsSaveButton =>
    FirstNameInput
        .Locator("xpath=ancestor::form")
        .GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    public ILocator SuccessfullyUpdatedMessage =>
        _page.GetByText(
            "Successfully Updated",
            new() { Exact = true }
        );

    public ILocator SuccessfullyDeletedMessage =>
    _page.GetByText(
        "Successfully Deleted",
        new() { Exact = true }
    );

    public ILocator FirstNameRequiredMessage =>
    FirstNameInput.Locator(
        "xpath=following::span[contains(@class,'oxd-input-field-error-message')][1]"
    );

    public ILocator LastNameRequiredMessage =>
        LastNameInput.Locator(
            "xpath=following::span[contains(@class,'oxd-input-field-error-message')][1]"
        );

    public ILocator EditButtonForEmployeeById(string employeeId) =>
        EmployeeRowById(employeeId)
            .Locator("button:has(i.bi-pencil-fill)");

    public ILocator DuplicateEmployeeIdMessage =>
    EmployeeIdInput.Locator(
        "xpath=following::span[contains(@class,'oxd-input-field-error-message')][1]"
    );

    /*firstAndMiddleName = QA Automation lastName = Employee*/
    public ILocator EmployeeRow(string employeeName)
    {
        var lastSpace = employeeName.LastIndexOf(' ');

        var firstAndMiddleName =
            employeeName[..lastSpace];

        var lastName =
            employeeName[(lastSpace + 1)..];

        return _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = firstAndMiddleName })
            .Filter(new() { HasText = lastName });
    }

    // Job stavka u meniju profila zaposlenog.
    public ILocator JobDetailsLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Job", Exact = true }
        );

    // Dugme za prekid radnog odnosa.
    public ILocator TerminateEmploymentButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Terminate Employment", Exact = true }
        );

    // Vidljivi modal za prekid radnog odnosa.
    public ILocator TerminateEmploymentDialog =>
        _page.Locator("div[role='dialog']:visible");

    // Datum prekida radnog odnosa unutar modala.
    public ILocator TerminationDateInput =>
        TerminateEmploymentDialog.GetByPlaceholder("yyyy-mm-dd");

    // Padajuća lista razloga prekida.
    public ILocator TerminationReasonDropdown =>
        TerminateEmploymentDialog.Locator(".oxd-select-text");

    // Polje Note unutar modala.
    public ILocator TerminationNoteInput =>
        TerminateEmploymentDialog.Locator("textarea");

    // Save dugme unutar modala.
    public ILocator TerminationSaveButton =>
        TerminateEmploymentDialog.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    // Dokaz da je zaposleni postao bivši zaposleni.
    public ILocator ActivateEmploymentButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Activate Employment", Exact = true }
        );

    #endregion

    #region Actions

    public async Task OpenAsync()
    {
        await PimMenu.ClickAsync();
    }

    public async Task OpenAddEmployeeFormAsync()
    {
        await AddEmployeeLink.ClickAsync();
    }

    public async Task FillEmployeeFormAsync(
     string firstName,
     string middleName,
     string lastName,
     string employeeId)
    {
        await FirstNameInput.FillAsync(firstName);
        await MiddleNameInput.FillAsync(middleName);
        await LastNameInput.FillAsync(lastName);
        await EmployeeIdInput.FillAsync(employeeId);
    }

    public async Task CreateEmployeeAsync(
        string firstName,
        string middleName,
        string lastName,
        string employeeId)
    {
        await FillEmployeeFormAsync(
            firstName,
            middleName,
            lastName,
            employeeId
        );

        await SaveButton.ClickAsync();
    }

    public async Task SearchByEmployeeNameAsync(string employeeName)
    {
        await EmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName }
            ).ClickAsync();

        await SearchButton.ClickAsync();
    }

    public async Task SearchByEmployeeIdAsync(string employeeId)
    {
        await EmployeeIdInput.FillAsync(employeeId);
        await SearchButton.ClickAsync();
    }

    /// <summary>
    /// Radimo test da Reset briše Employee ID filter i vraća listu zaposlenih
    /// </summary>
    /// <returns></returns>
    public async Task ResetFiltersAsync()
    {
        await ResetButton.ClickAsync();
    }

    public async Task SelectEmploymentStatusAsync(
    string employmentStatus)
    {
        await EmploymentStatusDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employmentStatus, Exact = true }
        ).ClickAsync();
    }

    public async Task SearchByEmploymentStatusAsync(
     string employmentStatus)
    {
        await SelectEmploymentStatusAsync(employmentStatus);
        await SearchButton.ClickAsync();
    }

    public async Task SearchByIncludeAsync(string includeValue)
    {
        await IncludeDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = includeValue, Exact = true }
        ).ClickAsync();

        await SearchButton.ClickAsync();
    }

    public async Task SearchBySupervisorNameAsync(
    string supervisorName)
    {
        await SupervisorNameInput.FillAsync(supervisorName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = supervisorName, Exact = true }
        ).ClickAsync();

        await SearchButton.ClickAsync();
    }

    public async Task SearchByJobTitleAsync(string jobTitle)
    {
        await JobTitleDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = jobTitle, Exact = true }
        ).ClickAsync();

        await SearchButton.ClickAsync();
    }

    public async Task SearchBySubUnitAsync(string subUnit)
    {
        await SelectSubUnitAsync(subUnit);
        await SearchButton.ClickAsync();
    }

    //kombinovanu metodu kada su oba polja popunjena
    public async Task SearchByStatusAndSubUnitAsync(
    string employmentStatus,
    string subUnit)
    {
        await SelectEmploymentStatusAsync(employmentStatus);
        await SelectSubUnitAsync(subUnit);
        await SearchButton.ClickAsync();
    }

    //prvo izdvajamo izbor Sub Unit-a od klika na Search.
    public async Task SelectSubUnitAsync(string subUnit)
    {
        await SubUnitDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = subUnit, Exact = true }
        ).ClickAsync();
    }

    public async Task DeleteEmployeeByIdAsync(string employeeId)
    {
        var employeeRow = EmployeeRowById(employeeId);

        await DeleteButtonForEmployeeById(employeeId).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await employeeRow.WaitForAsync(new()
        {
            State = WaitForSelectorState.Hidden,
            Timeout = 10000
        });
    }

    public async Task UpdateLastNameAsync(string updatedLastName)
    {
        await LastNameInput.ClickAsync();
        await LastNameInput.PressAsync("Control+A");
        await LastNameInput.FillAsync(updatedLastName);
        await LastNameInput.PressAsync("Tab");  //Tab napušta polje i omogućava OrangeHRM-u da registruje promenu pre klika na Save.

        await PersonalDetailsSaveButton.ClickAsync();
    }

    public async Task SubmitAddEmployeeFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    public async Task OpenEmployeeDetailsByIdAsync(string employeeId)
    {
        await EditButtonForEmployeeById(employeeId).ClickAsync();
    }

    // Prekida radni odnos trenutno otvorenom zaposlenom
    // kako bi postao Past Employee.
    public async Task TerminateEmployeeAsync(
        string terminationDate,
        string terminationReason,
        string note)
    {
        await JobDetailsLink.ClickAsync();

        await TerminateEmploymentButton.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await TerminateEmploymentButton.ClickAsync();

        await TerminateEmploymentDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await TerminationDateInput.FillAsync(terminationDate);

        await TerminationReasonDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new()
            {
                Name = terminationReason,
                Exact = true
            }
        ).ClickAsync();

        await TerminationNoteInput.FillAsync(note);
        await TerminationSaveButton.ClickAsync();

        await TerminateEmploymentDialog.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );

        await ActivateEmploymentButton.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    #endregion
}