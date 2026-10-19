using Microsoft.Playwright;

namespace OrangeHRM.Automation.Pages;

/// <summary>
/// Page Object Model za Performance modul.
/// </summary>
public class PerformancePage
{
    private readonly IPage _page;

    public PerformancePage(IPage page)
    {
        _page = page;
    }

    #region Locators

    // Performance stavka u levom glavnom meniju.
    public ILocator PerformanceMenu =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Performance", Exact = true }
        );

    // Naslov početne Employee Reviews stranice.
    public ILocator EmployeeReviewsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Employee Reviews", Exact = true }
        );

    // Employee Name filter.
    public ILocator EmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Search dugme.
    public ILocator SearchButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Search", Exact = true }
        );

    // Reset dugme.
    public ILocator ResetButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Reset", Exact = true }
        );

    // Configure dropdown u gornjoj navigaciji.
    public ILocator ConfigureMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Configure" });

    // Otvara Manage Reviews padajući meni.
    public ILocator ManageReviewsMenu =>
        _page.Locator(".oxd-topbar-body-nav-tab-item")
            .Filter(new() { HasText = "Manage Reviews" });

    // KPIs stavka iz Configure dropdown menija.
    public ILocator KpisLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "KPIs", Exact = true }
        );

    // Naslov KPI liste.
    public ILocator KpisHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Key Performance Indicators for Job Title",
                Exact = true
            }
        );

    // Add dugme na KPI listi.
    public ILocator AddButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }
        );

    // Naziv Add KPI forme nije semantički HTML heading,
    // zato ga pronalazimo prema vidljivom tekstu.
    public ILocator AddKpiHeading =>
        _page.GetByText(
            "Add Key Performance Indicator",
            new() { Exact = true }
        );

    // Validacione poruke praznih obaveznih polja.
    public ILocator RequiredMessages =>
        _page.GetByText(
            "Required",
            new() { Exact = true }
        );

    // Make Default Scale switch.
    public ILocator DefaultScaleCheckbox =>
        _page.GetByRole(AriaRole.Checkbox);

    // Save i Cancel dugmad KPI forme.
    public ILocator SaveButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save", Exact = true }
        );

    public ILocator CancelButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Cancel", Exact = true }
        );

    // Polje za naziv KPI-ja.
    public ILocator KpiNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Key Performance Indicator" })
            .Locator("input");

    // Job Title padajuća lista.
    public ILocator KpiJobTitleDropdown =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Job Title" })
            .Locator(".oxd-select-text");

    // Minimum i Maximum Rating polja.
    public ILocator MinimumRatingInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Minimum Rating" })
            .Locator("input");

    public ILocator MaximumRatingInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Maximum Rating" })
            .Locator("input");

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

    // Red konkretnog KPI-ja.
    public ILocator KpiRow(string kpiName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = kpiName });

    // Korpa u redu konkretnog KPI-ja.
    public ILocator DeleteKpiButton(string kpiName) =>
        KpiRow(kpiName)
            .Locator("button:has(i.bi-trash)");

    // Potvrda brisanja.
    public ILocator ConfirmDeleteButton =>
        _page.GetByRole(
            AriaRole.Button,
            new() { Name = "Yes, Delete" }
        );

    // Trackers stavka iz Configure dropdown menija.
    public ILocator TrackersLink =>
        _page.GetByRole(
            AriaRole.Menuitem,
            new() { Name = "Trackers", Exact = true }
        );

    // Naslov Performance Trackers liste.
    public ILocator PerformanceTrackersHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "Performance Trackers", Exact = true }
        );

    // Naslov Add Performance Tracker forme.
    public ILocator AddPerformanceTrackerHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Add Performance Tracker",
                Exact = true
            }
        );

    // Tracker Name polje.
    public ILocator TrackerNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Tracker Name" })
            .Locator("input");

    // Employee Name autocomplete polje.
    public ILocator TrackerEmployeeNameInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Employee Name" })
            .Locator("input");

    // Reviewers autocomplete polje.
    public ILocator ReviewersInput =>
        _page.Locator(".oxd-input-group")
            .Filter(new() { HasText = "Reviewers" })
            .Locator("input");

    // Red konkretnog trackera.
    public ILocator TrackerRow(string trackerName) =>
        _page.Locator(".oxd-table-card")
            .Filter(new() { HasText = trackerName });

    // Korpa u redu konkretnog trackera.
    public ILocator DeleteTrackerButton(string trackerName) =>
        TrackerRow(trackerName)
            .Locator("button:has(i.bi-trash)");

    // Stavka Manage Reviews unutar otvorenog padajućeg menija.
    public ILocator ManagerReviewsLink =>
        _page.Locator(".oxd-dropdown-menu")
            .GetByText(
                "Manage Reviews",
                new() { Exact = true }
            );

    // Stavka My Reviews iz Manage Reviews padajućeg menija.
    public ILocator MyReviewsLink =>
        _page.Locator(".oxd-topbar-body-nav-tab-link")
            .Filter(new() { HasText = "My Reviews" });

    // Direktne stavke gornjeg menija.
    public ILocator MyTrackersLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "My Trackers", Exact = true }
        );

    public ILocator EmployeeTrackersLink =>
        _page.GetByRole(
            AriaRole.Link,
            new() { Name = "Employee Trackers", Exact = true }
        );

    // Naslovi pojedinačnih stranica.
    public ILocator ManagePerformanceReviewsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Manage Performance Reviews",
                Exact = true
            }
        );

    public ILocator MyReviewsHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new() { Name = "My Reviews", Exact = true }
        );

    public ILocator MyPerformanceTrackersHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "My Performance Trackers",
                Exact = true
            }
        );

    public ILocator EmployeePerformanceTrackersHeading =>
        _page.GetByRole(
            AriaRole.Heading,
            new()
            {
                Name = "Employee Performance Trackers",
                Exact = true
            }
        );

    // Poruka u sadržaju stranice, bez istoimene toast poruke.
    public ILocator NoRecordsFoundMessage =>
        _page.Locator("span.oxd-text--span")
            .Filter(new() { HasText = "No Records Found" });

    #endregion

    #region Actions

    // Otvara Performance modul.
    public async Task OpenAsync()
    {
        await PerformanceMenu.ClickAsync();
    }

    // Otvara Configure → KPIs.
    public async Task OpenKpisAsync()
    {
        await ConfigureMenu.ClickAsync();
        await KpisLink.ClickAsync();

        await KpisHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Add KPI formu.
    public async Task OpenAddKpiFormAsync()
    {
        await AddButton.ClickAsync();

        await AddKpiHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava čuvanje prazne KPI forme.
    public async Task SaveEmptyKpiFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Kreira KPI sa validnim podacima.
    public async Task CreateKpiAsync(
        string kpiName,
        string jobTitle,
        string minimumRating,
        string maximumRating)
    {
        await KpiNameInput.FillAsync(kpiName);

        await KpiJobTitleDropdown.ClickAsync();

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = jobTitle, Exact = true }
        ).ClickAsync();

        await MinimumRatingInput.FillAsync(minimumRating);
        await MaximumRatingInput.FillAsync(maximumRating);

        await SaveButton.ClickAsync();
    }

    // Briše KPI i čeka da njegov red nestane.
    public async Task DeleteKpiAsync(string kpiName)
    {
        await DeleteKpiButton(kpiName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await KpiRow(kpiName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Configure → Trackers.
    public async Task OpenTrackersAsync()
    {
        await ConfigureMenu.ClickAsync();
        await TrackersLink.ClickAsync();

        await PerformanceTrackersHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara Add Performance Tracker formu.
    public async Task OpenAddTrackerFormAsync()
    {
        await AddButton.ClickAsync();

        await AddPerformanceTrackerHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Pokušava čuvanje prazne Tracker forme.
    public async Task SaveEmptyTrackerFormAsync()
    {
        await SaveButton.ClickAsync();
    }

    // Kreira Performance Tracker.
    public async Task CreateTrackerAsync(
        string trackerName,
        string employeeName,
        string reviewerName)
    {
        await TrackerNameInput.FillAsync(trackerName);

        // Employee Name je autocomplete polje.
        await TrackerEmployeeNameInput.FillAsync(employeeName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = employeeName, Exact = true }
        ).ClickAsync();

        // Reviewer je takođe autocomplete polje.
        await ReviewersInput.FillAsync(reviewerName);

        await _page.GetByRole(
            AriaRole.Option,
            new() { Name = reviewerName, Exact = true }
        ).ClickAsync();

        await SaveButton.ClickAsync();
    }

    // Briše tracker i čeka da njegov red nestane.
    public async Task DeleteTrackerAsync(string trackerName)
    {
        await DeleteTrackerButton(trackerName).ClickAsync();
        await ConfirmDeleteButton.ClickAsync();

        await TrackerRow(trackerName).WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 10000
            }
        );
    }

    // Otvara Manager Reviews.
    public async Task OpenManagerReviewsAsync()
    {
        await ManageReviewsMenu.ClickAsync();

        await ManagerReviewsLink.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );

        await ManagerReviewsLink.ClickAsync();

        await ManagePerformanceReviewsHeading.WaitForAsync(
            new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            }
        );
    }

    // Otvara My Reviews.
    public async Task OpenMyReviewsAsync()
    {
        await ManageReviewsMenu.ClickAsync();
        await MyReviewsLink.ClickAsync();

        await MyReviewsHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    // Otvara My Trackers.
    public async Task OpenMyTrackersAsync()
    {
        await MyTrackersLink.ClickAsync();

        await MyPerformanceTrackersHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    // Otvara Employee Trackers.
    public async Task OpenEmployeeTrackersAsync()
    {
        await EmployeeTrackersLink.ClickAsync();

        await EmployeePerformanceTrackersHeading.WaitForAsync(
            new() { State = WaitForSelectorState.Visible }
        );
    }

    #endregion
}