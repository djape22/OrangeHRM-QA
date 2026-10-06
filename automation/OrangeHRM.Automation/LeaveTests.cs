using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;
using Microsoft.Playwright;

namespace OrangeHRM.Automation;

[TestFixture]
public class LeaveTests : PageTest
{
    private async Task<LeavePage> LoginAndOpenLeaveListAsync()
    {
        var loginPage = new LoginPage(Page);
        var leavePage = new LeavePage(Page);

        await loginPage.OpenAsync();

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        await leavePage.OpenLeaveListAsync();

        return leavePage;
    }

    //Metoda za bezbedno čišćenje
    private async Task CleanupLeaveTypeAsync(
        LeavePage leavePage,
        string leaveTypeName)
    {
        await leavePage.OpenLeaveTypesAsync();

        try
        {
            await leavePage.LeaveTypeRow(leaveTypeName)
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
            return;
        }

        await leavePage.DeleteLeaveTypeAsync(leaveTypeName);
    }

    // Ako test padne nakon dodeljivanja odsustva,
    // ova metoda pronalazi Scheduled zahtev i otkazuje ga.
    private async Task CleanupAssignedLeaveAsync(
        LeavePage leavePage,
        string leaveDate,
        string employeeName,
        string comment)
    {
        await leavePage.OpenLeaveListAsync();

        await leavePage.SearchLeaveRequestAsync(
            leaveDate,
            employeeName,
            "Scheduled"
        );

        var scheduledRow =
            leavePage.LeaveRequestRow(comment);

        try
        {
            // Čekamo da se pronađeni zahtev pojavi.
            await scheduledRow.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 10000
                }
            );
        }
        catch (System.TimeoutException)
        {
            // Zahtev ne postoji ili je već otkazan.
            return;
        }

        await leavePage.CancelLeaveAsync(comment);
    }

    [Test]
    public async Task TC_LEAVE_SMOKE_001_AdminCanOpenLeaveList()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        await Expect(leavePage.LeaveListHeading)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_LEAVE_TYPE_001_CreateAndDeleteLeaveType()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var leaveTypeName = $"QA Auto Leave {uniqueCode}";
        var leaveTypeCreated = false;

        try
        {
            // Otvaranje Leave Types stranice
            await leavePage.OpenLeaveTypesAsync();

            await Expect(leavePage.LeaveTypesHeading)
                .ToBeVisibleAsync();

            // Kreiranje privremenog Leave Type-a
            await leavePage.OpenAddLeaveTypeFormAsync();
            await leavePage.CreateLeaveTypeAsync(leaveTypeName);

            leaveTypeCreated = true;

            await Expect(leavePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            await Expect(leavePage.LeaveTypeRow(leaveTypeName))
                .ToBeVisibleAsync();

            // Brisanje privremenog Leave Type-a
            await leavePage.DeleteLeaveTypeAsync(leaveTypeName);

            leaveTypeCreated = false;

            await Expect(leavePage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(leavePage.LeaveTypeRow(leaveTypeName))
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Ako test padne posle kreiranja, uklanjamo testni podatak
            if (leaveTypeCreated)
            {
                await CleanupLeaveTypeAsync(
                    leavePage,
                    leaveTypeName
                );
            }
        }
    }

    [Test]
    public async Task TC_LEAVE_ENTITLEMENT_001_SearchEmployeeEntitlement()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        // Otvaramo stranicu za pretragu entitlementa zaposlenih.
        await leavePage.OpenEmployeeEntitlementsAsync();

        await Expect(leavePage.LeaveEntitlementsHeading)
            .ToBeVisibleAsync();

        // Pretražujemo godišnji odmor našeg stalnog testnog zaposlenog.
        await leavePage.SearchEmployeeEntitlementsAsync(
            TestSettings.TestEmployeeName,
            TestSettings.TestLeaveType
        );

        var entitlementRow =
            leavePage.EntitlementRow(TestSettings.TestLeaveType);

        // Proveravamo da postoji zapis za QA Annual Leave.
        await Expect(entitlementRow)
            .ToBeVisibleAsync();

        // Proveravamo da je entitlement ručno dodat.
        await Expect(entitlementRow)
            .ToContainTextAsync("Added");

        // Proveravamo ukupno dodeljenih 25.00 dana.
        await Expect(
            leavePage.TotalEntitlement(
                TestSettings.TestLeaveEntitlementDays
            )
        ).ToBeVisibleAsync();
    }


    [Test]
    public async Task TC_LEAVE_VALIDATION_001_RequiredFields()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        await leavePage.OpenAssignLeaveAsync();

        await Expect(leavePage.AssignLeaveHeading)
            .ToBeVisibleAsync();

        // Pokušavamo da pošaljemo potpuno praznu formu.
        await leavePage.SubmitEmptyAssignLeaveAsync();

        // Svako obavezno polje treba da prikaže poruku Required.
        await Expect(
            leavePage.RequiredMessageFor("Employee Name")
        ).ToBeVisibleAsync();

        await Expect(
            leavePage.RequiredMessageFor("Leave Type")
        ).ToBeVisibleAsync();

        await Expect(
            leavePage.RequiredMessageFor("From Date")
        ).ToBeVisibleAsync();

        await Expect(
            leavePage.RequiredMessageFor("To Date")
        ).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC_LEAVE_VALIDATION_002_ToDateBeforeFromDate()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        await leavePage.OpenAssignLeaveAsync();

        await Expect(leavePage.AssignLeaveHeading)
            .ToBeVisibleAsync();

        // Završni datum namerno postavljamo pre početnog datuma.
        await leavePage.EnterAssignLeaveDatesAsync(
            "2026-10-20",
            "2026-10-19"
        );

        // OrangeHRM treba da odbije neispravan redosled datuma.
        await Expect(leavePage.InvalidDateRangeMessage)
            .ToBeVisibleAsync();
    }
    [Test]
    public async Task TC_LEAVE_ASSIGN_001_AssignAndCancelLeave()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        // Jedinstveni kod sprečava mešanje zapisa iz različitih pokretanja.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var comment = $"QA automated leave {uniqueCode}";
        var leaveAssigned = false;

        try
        {
            // Otvaramo formu za dodeljivanje odsustva.
            await leavePage.OpenAssignLeaveAsync();

            await Expect(leavePage.AssignLeaveHeading)
                .ToBeVisibleAsync();

            // Dodeljujemo jedan ceo dan godišnjeg odmora.
            await leavePage.AssignLeaveAsync(
                TestSettings.TestEmployeeName,
                TestSettings.TestLeaveType,
                TestSettings.TestLeaveDate,
                comment
            );

            // Od ovog trenutka finally mora da očisti zahtev ako test padne.
            leaveAssigned = true;

            await Expect(leavePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // Proveravamo da se zahtev nalazi u Leave Listi
            // sa statusom Scheduled i stanjem od 24 dana.
            await leavePage.OpenLeaveListAsync();

            await leavePage.SearchLeaveRequestAsync(
                TestSettings.TestLeaveDate,
                TestSettings.TestEmployeeName,
                "Scheduled"
            );

            var scheduledRow =
                leavePage.LeaveRequestRow(comment);

            await Expect(scheduledRow)
                .ToBeVisibleAsync();

            await Expect(scheduledRow)
                .ToContainTextAsync(TestSettings.TestLeaveType);

            await Expect(scheduledRow)
                .ToContainTextAsync("Scheduled");

            await Expect(scheduledRow)
                .ToContainTextAsync("24.00");

            // Otkazujemo napravljeno odsustvo.
            await leavePage.CancelLeaveAsync(comment);

            await Expect(leavePage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            // Scheduled zapis treba da nestane iz trenutnih rezultata.
            await Expect(scheduledRow)
                .ToHaveCountAsync(0);

            leaveAssigned = false;

            // Proveravamo da zahtev sada postoji kao Cancelled
            // i da je stanje vraćeno na 25 dana.
            await leavePage.OpenLeaveListAsync();

            await leavePage.SearchLeaveRequestAsync(
                TestSettings.TestLeaveDate,
                TestSettings.TestEmployeeName,
                "Cancelled"
            );

            var cancelledRow =
                leavePage.LeaveRequestRow(comment);

            await Expect(cancelledRow)
                .ToBeVisibleAsync();

            await Expect(cancelledRow)
                .ToContainTextAsync("Cancelled");

            await Expect(cancelledRow)
                .ToContainTextAsync(
                    TestSettings.TestLeaveEntitlementDays
                );
        }
        finally
        {
            // Izvršava se ako test padne nakon uspešnog Assign koraka.
            if (leaveAssigned)
            {
                await CleanupAssignedLeaveAsync(
                    leavePage,
                    TestSettings.TestLeaveDate,
                    TestSettings.TestEmployeeName,
                    comment
                );
            }
        }
    }
}