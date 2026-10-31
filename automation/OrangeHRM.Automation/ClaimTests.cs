using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;

namespace OrangeHRM.Automation;

[TestFixture]
public class ClaimTests : PageTest
{
    // Prijavljuje administratora i otvara Claim modul.
    private async Task<ClaimPage> LoginAndOpenClaimAsync()
    {
        var loginPage = new LoginPage(Page);
        var claimPage = new ClaimPage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await claimPage.OpenAsync();

        return claimPage;
    }

    // Bezbedno uklanja Event ako glavni test padne
    private async Task CleanupEventAsync(
      ClaimPage claimPage,
      string eventName)
    {
        // Završavamo brisanje ako je modal ostao otvoren.
        if (await claimPage.ConfirmDeleteButton.IsVisibleAsync())
        {
            await claimPage.ConfirmDeleteButton.ClickAsync();

            await claimPage.ConfirmationDialog.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 10000
                }
            );

            return;
        }

        await claimPage.OpenAsync();
        await claimPage.OpenEventsAsync();

        try
        {
            await claimPage.EventRow(eventName)
                .WaitForAsync(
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

        await claimPage.DeleteEventAsync(eventName);
    }

    private async Task CleanupExpenseTypeAsync(
    ClaimPage claimPage,
    string expenseTypeName)
    {
        // Ako je test pao dok je confirmation modal otvoren,
        // završavamo već započeto brisanje.
        if (await claimPage.ConfirmDeleteButton.IsVisibleAsync())
        {
            await claimPage.ConfirmDeleteButton.ClickAsync();

            await claimPage.ConfirmationDialog.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 10000
                }
            );

            return;
        }

        await claimPage.OpenExpenseTypesAsync();

        try
        {
            await claimPage.ExpenseTypeRow(expenseTypeName)
                .WaitForAsync(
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

        await claimPage.DeleteExpenseTypeAsync(
            expenseTypeName
        );
    }

    [Test]
    public async Task TC_CLAIM_SMOKE_001_AdminCanOpenEmployeeClaims()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        // Proveravamo da administrator može da otvori
        // početnu Employee Claims stranicu.
        await Expect(claimPage.EmployeeClaimsHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_CLAIM_EVENT_VALIDATION_001_EventNameIsRequired()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        // Otvaramo Events konfiguraciju.
        await claimPage.OpenEventsAsync();

        await Expect(claimPage.EventsHeading)
            .ToBeVisibleAsync();

        // Otvaramo Add Event formu.
        await claimPage.OpenAddEventFormAsync();

        // Pokušavamo čuvanje bez unosa obaveznog imena.
        await claimPage.SaveEmptyEventFormAsync();

        // Event Name mora prikazati Required poruku.
        await Expect(claimPage.RequiredMessage)
            .ToBeVisibleAsync();

        // Forma mora ostati otvorena nakon neuspešnog čuvanja.
        await Expect(claimPage.AddEventHeading)
            .ToBeVisibleAsync();



    }

    [Test]
    public async Task TC_CLAIM_EVENT_001_CreateAndDeleteEvent()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var eventName =
            $"QA Claim Event {uniqueCode}";

        var eventCreated = false;

        try
        {
            // Otvaramo Events listu i Add Event formu.
            await claimPage.OpenEventsAsync();
            await claimPage.OpenAddEventFormAsync();

            // Kreiramo aktivan testni događaj.
            await claimPage.CreateEventAsync(
                eventName,
                "QA automated Claim event",
                true
            );

            eventCreated = true;

            // Proveravamo potvrdu uspešnog čuvanja.
            await Expect(claimPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // Proveravamo da se Event pojavio u tabeli.
            await Expect(claimPage.EventRow(eventName))
                .ToBeVisibleAsync();

            await Expect(claimPage.EventRow(eventName))
                .ToContainTextAsync("Active");

            // Brišemo testni Event.
            await claimPage.DeleteEventAsync(eventName);

            eventCreated = false;

            await Expect(claimPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(claimPage.EventRow(eventName))
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Ako test padne nakon kreiranja,
            // uklanjamo zaostali testni podatak.
            if (eventCreated)
            {
                await CleanupEventAsync(
                    claimPage,
                    eventName
                );
            }
        }
    }

    [Test]
    public async Task TC_CLAIM_EXPENSE_VALIDATION_001_NameIsRequired()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        await claimPage.OpenExpenseTypesAsync();
        await claimPage.OpenAddExpenseTypeFormAsync();

        var originalActiveState =
            await claimPage.ExpenseTypeActiveCheckbox
                .IsCheckedAsync();

        await claimPage.SaveEmptyExpenseTypeFormAsync();

        await Expect(claimPage.RequiredMessage)
            .ToBeVisibleAsync();

        await Expect(claimPage.AddExpenseTypeHeading)
            .ToBeVisibleAsync();

        // Proveravamo da neuspešno čuvanje nije promenilo switch.
        if (originalActiveState)
        {
            await Expect(claimPage.ExpenseTypeActiveCheckbox)
                .ToBeCheckedAsync();
        }
        else
        {
            await Expect(claimPage.ExpenseTypeActiveCheckbox)
                .Not.ToBeCheckedAsync();
        }
    }

    [Test]
    public async Task TC_CLAIM_EXPENSE_001_CreateAndDeleteExpenseType()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var expenseTypeName =
            $"QA Automation Expense {uniqueCode}";

        var expenseTypeCreated = false;

        try
        {
            await claimPage.OpenExpenseTypesAsync();
            await claimPage.OpenAddExpenseTypeFormAsync();

            await claimPage.CreateExpenseTypeAsync(
                expenseTypeName,
                "QA automated claim expense type",
                true
            );

            expenseTypeCreated = true;

            await Expect(claimPage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            var expenseTypeRow =
                claimPage.ExpenseTypeRow(expenseTypeName);

            await Expect(expenseTypeRow)
                .ToBeVisibleAsync();

            await Expect(expenseTypeRow)
                .ToContainTextAsync("Active");

            await claimPage.DeleteExpenseTypeAsync(
                expenseTypeName
            );

            expenseTypeCreated = false;

            await Expect(claimPage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(expenseTypeRow)
                .ToHaveCountAsync(0);
        }
        finally
        {
            if (expenseTypeCreated)
            {
                await CleanupExpenseTypeAsync(
                    claimPage,
                    expenseTypeName
                );
            }
        }
    }

    [Test]
    public async Task TC_CLAIM_REQUEST_VALIDATION_001_EventAndCurrencyAreRequired()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        await claimPage.OpenSubmitClaimAsync();
        await claimPage.CreateEmptyClaimRequestAsync();

        // Event i Currency treba da prikažu po jednu Required poruku.
        await Expect(claimPage.RequiredMessage)
            .ToHaveCountAsync(2);

        // Neuspešno kreiranje ostavlja korisnika na istoj formi.
        await Expect(claimPage.CreateClaimRequestHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_CLAIM_REQUEST_001_CreateAndCancelClaimRequest()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var remarks =
            $"QA automated claim {uniqueCode}";

        var claimCreated = false;
        var claimCancelled = false;

        try
        {
            await claimPage.OpenSubmitClaimAsync();

            await claimPage.CreateClaimRequestAsync(
                "QA Claim Request Event",
                "Euro",
                remarks
            );

            claimCreated = true;

            // Novokreirani zahtev još nije poslat na odobravanje.
            await Expect(claimPage.ClaimStatusInput)
                  .ToHaveValueAsync("Initiated");

            await claimPage.CancelClaimRequestAsync();

            claimCancelled = true;

            // Zahtev pronalazimo prema jedinstvenom Remarks tekstu,
            // pa drugi Cancelled zapisi ne mogu da poremete proveru.
            var cancelledClaimRow =
                claimPage.ClaimRequestRow(remarks);

            await Expect(cancelledClaimRow)
                .ToBeVisibleAsync(
                    new() { Timeout = 10000 }
                );

            await Expect(cancelledClaimRow)
                .ToContainTextAsync("Cancelled");
        }
        finally
        {
            // Ako test padne nakon kreiranja, pokušavamo da zahtev
            // ostavimo u bezbednom statusu Cancelled.
            if (claimCreated && !claimCancelled)
            {
                await claimPage.CancelClaimRequestAsync();
            }
        }
    }

    [Test]
    public async Task TC_CLAIM_ASSIGN_VALIDATION_001_RequiredFieldsAreDisplayed()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        await claimPage.OpenAssignClaimAsync();
        await claimPage.CreateEmptyAssignedClaimAsync();

        // Employee Name, Event i Currency su obavezni.
        await Expect(claimPage.RequiredMessage)
            .ToHaveCountAsync(3);

        // Neuspešno kreiranje ostavlja formu otvorenom.
        await Expect(claimPage.CreateClaimRequestHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_CLAIM_ASSIGN_001_AssignExpenseAndSubmitClaim()
    {
        var claimPage =
            await LoginAndOpenClaimAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var remarks =
            $"QA assigned claim {uniqueCode}";

        var expenseDate =
            DateTime.Today.ToString("yyyy-MM-dd");

        await claimPage.OpenAssignClaimAsync();

        await claimPage.CreateAssignedClaimAsync(
            "QA",
            "QA Automation Employee",
            "QA Claim Request Event",
            "Euro",
            remarks
        );

        await Expect(claimPage.ClaimStatusInput)
            .ToHaveValueAsync("Initiated");

        await claimPage.AddExpenseAsync(
            "QA Claim Expense Type",
            expenseDate,
            "100",
            "QA assigned expense"
        );

        await Expect(
            claimPage.ClaimTotalAmount("Euro", "100.00")
        ).ToBeVisibleAsync();

        await claimPage.SubmitAssignedClaimAsync();

        await Expect(claimPage.ClaimStatusInput)
            .ToHaveValueAsync(
                "Paid",
                new() { Timeout = 10000 }
            );

        // Assigned/Paid zahtevi ostaju u audit istoriji.
        // OrangeHRM ne omogućava njihovo brisanje kroz UI.
    }

}