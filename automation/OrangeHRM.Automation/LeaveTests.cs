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
}