using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class PerformanceTests : PageTest
{
    // Prijavljuje administratora i otvara Performance modul.
    private async Task<PerformancePage>
        LoginAndOpenPerformanceAsync()
    {
        var loginPage = new LoginPage(Page);
        var performancePage = new PerformancePage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await performancePage.OpenAsync();

        return performancePage;
    }

    // Uklanja testni KPI ako test padne posle kreiranja.
    private async Task CleanupKpiAsync(
        PerformancePage performancePage,
        string kpiName)
    {
        await performancePage.OpenAsync();
        await performancePage.OpenKpisAsync();

        var kpiRow =
            performancePage.KpiRow(kpiName);

        try
        {
            await kpiRow.WaitForAsync(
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

        await performancePage.DeleteKpiAsync(kpiName);
    }

    // Uklanja testni tracker ako test padne.
    private async Task CleanupTrackerAsync(
        PerformancePage performancePage,
        string trackerName)
    {
        await performancePage.OpenAsync();
        await performancePage.OpenTrackersAsync();

        var trackerRow =
            performancePage.TrackerRow(trackerName);

        try
        {
            await trackerRow.WaitForAsync(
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

        await performancePage.DeleteTrackerAsync(trackerName);
    }

    [Test]
    public async Task
    TC_PERFORMANCE_SMOKE_001_AdminCanOpenEmployeeReviews()
    {
        var performancePage =
            await LoginAndOpenPerformanceAsync();

        // Proveravamo da je otvorena početna Performance stranica.
        await Expect(performancePage.EmployeeReviewsHeading)
            .ToBeVisibleAsync();

        // Proveravamo osnovne filtere i kontrole.
        await Expect(performancePage.EmployeeNameInput)
            .ToBeVisibleAsync();

        await Expect(performancePage.SearchButton)
            .ToBeVisibleAsync();

        await Expect(performancePage.ResetButton)
            .ToBeVisibleAsync();

        await Expect(performancePage.ConfigureMenu)
            .ToBeVisibleAsync();

        await Expect(performancePage.ManageReviewsMenu)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
TC_PERFORMANCE_KPI_VALIDATION_001_RequiredFieldsAreDisplayed()
    {
        var performancePage =
            await LoginAndOpenPerformanceAsync();

        await performancePage.OpenKpisAsync();
        await performancePage.OpenAddKpiFormAsync();

        // Switch mora podrazumevano biti isključen.
        await Expect(performancePage.DefaultScaleCheckbox)
            .Not.ToBeCheckedAsync();

        // Pokušavamo čuvanje potpuno prazne forme.
        await performancePage.SaveEmptyKpiFormAsync();

        // KPI, Job Title, Minimum i Maximum Rating su obavezni.
        await Expect(performancePage.RequiredMessages)
            .ToHaveCountAsync(4);

        // Forma mora ostati otvorena.
        await Expect(performancePage.AddKpiHeading)
            .ToBeVisibleAsync();

        // Switch ostaje isključen posle neuspešnog čuvanja.
        await Expect(performancePage.DefaultScaleCheckbox)
            .Not.ToBeCheckedAsync();

        // Cancel zatvara formu bez kreiranja KPI zapisa.
        await performancePage.CancelButton.ClickAsync();

        await Expect(performancePage.AddKpiHeading)
            .ToBeHiddenAsync();

        await Expect(performancePage.KpisHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
TC_PERFORMANCE_KPI_001_CreateAndDeleteKpi()
    {
        var performancePage =
            await LoginAndOpenPerformanceAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var kpiName =
            $"QA Automation Quality {uniqueCode}";

        var minimumRating = "1";
        var maximumRating = "5";

        var kpiCreated = false;

        try
        {
            await performancePage.OpenKpisAsync();
            await performancePage.OpenAddKpiFormAsync();

            // Kreiramo privremeni KPI.
            await performancePage.CreateKpiAsync(
                kpiName,
                TestSettings.TestJobTitle,
                minimumRating,
                maximumRating
            );

            kpiCreated = true;

            await Expect(performancePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            var kpiRow =
                performancePage.KpiRow(kpiName);

            // Proveravamo prikaz sačuvanog KPI-ja.
            await Expect(kpiRow)
                .ToBeVisibleAsync();

            await Expect(kpiRow)
                .ToContainTextAsync(TestSettings.TestJobTitle);

            await Expect(kpiRow)
                .ToContainTextAsync(minimumRating);

            await Expect(kpiRow)
                .ToContainTextAsync(maximumRating);

            // Brišemo privremeni KPI.
            await performancePage.DeleteKpiAsync(kpiName);

            kpiCreated = false;

            await Expect(performancePage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(kpiRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            if (kpiCreated)
            {
                await CleanupKpiAsync(
                    performancePage,
                    kpiName
                );
            }
        }
    }

    [Test]
    public async Task
TC_PERFORMANCE_TRACKER_VALIDATION_001_RequiredFieldsAreDisplayed()
    {
        var performancePage =
            await LoginAndOpenPerformanceAsync();

        await performancePage.OpenTrackersAsync();
        await performancePage.OpenAddTrackerFormAsync();

        // Pokušavamo čuvanje potpuno prazne forme.
        await performancePage.SaveEmptyTrackerFormAsync();

        // Tracker Name, Employee Name i Reviewers su obavezni.
        await Expect(performancePage.RequiredMessages)
            .ToHaveCountAsync(3);

        // Nevalidna forma mora ostati otvorena.
        await Expect(performancePage.AddPerformanceTrackerHeading)
            .ToBeVisibleAsync();

        // Cancel zatvara formu bez kreiranja trackera.
        await performancePage.CancelButton.ClickAsync();

        await Expect(performancePage.AddPerformanceTrackerHeading)
            .ToBeHiddenAsync();

        await Expect(performancePage.PerformanceTrackersHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task
TC_PERFORMANCE_TRACKER_001_CreateAndDeleteTracker()
    {
        var performancePage =
            await LoginAndOpenPerformanceAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var trackerName =
            $"QA Performance Tracker {uniqueCode}";

        var trackerCreated = false;

        try
        {
            await performancePage.OpenTrackersAsync();
            await performancePage.OpenAddTrackerFormAsync();

            // Kreiramo privremeni tracker.
            await performancePage.CreateTrackerAsync(
                trackerName,
                TestSettings.TestEmployeeName,
                TestSettings.TestSupervisorName
            );

            trackerCreated = true;

            await Expect(performancePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            var trackerRow =
                performancePage.TrackerRow(trackerName);

            // Proveravamo da je tracker prikazan u tabeli.
            await Expect(trackerRow)
                .ToBeVisibleAsync();

            await Expect(trackerRow)
                .ToContainTextAsync(trackerName);

            // Brišemo privremeni tracker.
            await performancePage.DeleteTrackerAsync(trackerName);

            trackerCreated = false;

            await Expect(performancePage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(trackerRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            if (trackerCreated)
            {
                await CleanupTrackerAsync(
                    performancePage,
                    trackerName
                );
            }
        }
    }

    [Test]
    public async Task
TC_PERFORMANCE_NAVIGATION_001_AdminCanOpenReviewAndTrackerSections()
    {
        var performancePage =
            await LoginAndOpenPerformanceAsync();

        // Manager Reviews
        await performancePage.OpenManagerReviewsAsync();

        await Expect(performancePage.ManagePerformanceReviewsHeading)
            .ToBeVisibleAsync();

        await Expect(performancePage.NoRecordsFoundMessage)
            .ToBeVisibleAsync();

        // My Reviews
        await performancePage.OpenMyReviewsAsync();

        await Expect(performancePage.MyReviewsHeading)
            .ToBeVisibleAsync();

        await Expect(performancePage.NoRecordsFoundMessage)
            .ToBeVisibleAsync();

        // My Trackers
        await performancePage.OpenMyTrackersAsync();

        await Expect(performancePage.MyPerformanceTrackersHeading)
            .ToBeVisibleAsync();

        await Expect(performancePage.NoRecordsFoundMessage)
            .ToBeVisibleAsync();

        // Employee Trackers
        await performancePage.OpenEmployeeTrackersAsync();

        await Expect(
            performancePage.EmployeePerformanceTrackersHeading
        ).ToBeVisibleAsync();

        await Expect(performancePage.NoRecordsFoundMessage)
            .ToBeVisibleAsync();
    }
}
