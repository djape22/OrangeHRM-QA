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

    // Čisti zahtev koji je napravio ESS korisnik.
    // Zahtev može biti Pending Approval ili Scheduled,
    // zavisno od koraka na kojem je test eventualno pao.
    private async Task CleanupEssLeaveRequestAsync(
        LoginPage loginPage,
        LeavePage leavePage,
        string leaveDate,
        string employeeName,
        string comment,
        bool adminLoggedIn)
    {
        // Ako je test pao dok je ESS korisnik još bio prijavljen,
        // čistimo sesiju i prijavljujemo administratora.
        if (!adminLoggedIn)
        {
            await Context.ClearCookiesAsync();

            await loginPage.OpenAsync();

            await loginPage.LoginAsync(
                TestSettings.AdminUsername,
                TestSettings.AdminPassword
            );
        }

        // Zahtev prvo tražimo kao Pending Approval,
        // a zatim kao Scheduled ako je već bio odobren.
        var possibleStatuses = new[]
        {
        "Pending Approval",
        "Scheduled"
    };

        foreach (var status in possibleStatuses)
        {
            await leavePage.OpenLeaveListAsync();

            await leavePage.SearchLeaveRequestAsync(
                leaveDate,
                employeeName,
                status
            );

            var requestRow =
                leavePage.LeaveRequestRow(comment);

            try
            {
                await requestRow.WaitForAsync(
                    new()
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = 5000
                    }
                );
            }
            catch (System.TimeoutException)
            {
                // Zahtev nije pronađen sa ovim statusom,
                // pa proveravamo sledeći mogući status.
                continue;
            }

            // Otkazivanje vraća iskorišćeni dan zaposlenom.
            await leavePage.CancelLeaveAsync(comment);
            return;
        }
    }

    // Ako test pola dana padne posle kreiranja zahteva,
    // metoda otvara My Leave i pokušava da ga otkaže.
    private async Task CleanupOwnLeaveRequestAsync(
        LeavePage leavePage,
        string comment)
    {
        await leavePage.OpenMyLeaveAsync();

        var cancelButton =
            leavePage.CancelOwnLeaveButton(comment);

        try
        {
            // Dugme postoji samo ako zahtev još može da se otkaže.
            await cancelButton.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            // Zahtev ne postoji ili je već otkazan.
            return;
        }

        await leavePage.CancelOwnLeaveAsync(comment);
    }

    // Briše privremeni praznik ako test padne nakon kreiranja.
    private async Task CleanupHolidayAsync(
        LeavePage leavePage,
        string holidayName)
    {
        await leavePage.OpenHolidaysAsync();

        var holidayRow =
            leavePage.HolidayRow(holidayName);

        try
        {
            await holidayRow.WaitForAsync(
                new()
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5000
                }
            );
        }
        catch (System.TimeoutException)
        {
            // Praznik ne postoji ili je već obrisan.
            return;
        }

        await leavePage.DeleteHolidayAsync(holidayName);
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

    [Test]
    public async Task TC_LEAVE_APPROVAL_001_ESSApplyAdminApproveAndCleanup()
    {
        var loginPage = new LoginPage(Page);
        var leavePage = new LeavePage(Page);

        // Jedinstveni komentar razlikuje ovaj zahtev
        // od svih prethodnih i paralelnih zahteva.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var comment = $"QA ESS approval {uniqueCode}";

        // Pokazuje da zahtev možda mora biti očišćen u finally bloku.
        var leaveRequestCreated = false;

        // Pokazuje da li je trenutno prijavljen administrator.
        var adminLoggedIn = false;

        try
        {
            // 1. PRIJAVA ESS KORISNIKA
            await loginPage.OpenAsync();

            await loginPage.LoginAsync(
                TestSettings.EssUsername,
                TestSettings.EssPassword
            );

            // 2. ESS KORISNIK PODNOSI ZAHTEV
            await leavePage.OpenApplyLeaveAsync();

            await Expect(leavePage.ApplyLeaveHeading)
                .ToBeVisibleAsync();

            await leavePage.ApplyForLeaveAsync(
                TestSettings.TestLeaveType,
                TestSettings.TestLeaveDate,
                comment
            );

            // Od ovog trenutka finally mora pokušati čišćenje
            // ako test padne u nekom narednom koraku.
            leaveRequestCreated = true;

            await Expect(leavePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // 3. PROVERA ZAHTEVA U MY LEAVE
            await leavePage.OpenMyLeaveAsync();

            await Expect(leavePage.MyLeaveHeading)
                .ToBeVisibleAsync();

            var essRequestRow =
                leavePage.LeaveRequestRow(comment);

            await Expect(essRequestRow)
                .ToBeVisibleAsync();

            await Expect(essRequestRow)
                .ToContainTextAsync("Pending Approval");

            await Expect(essRequestRow)
                .ToContainTextAsync("24.00");

            // 4. ODJAVA ESS KORISNIKA
            await loginPage.LogoutAsync();

            // 5. PRIJAVA ADMINISTRATORA
            await loginPage.LoginAsync(
                TestSettings.AdminUsername,
                TestSettings.AdminPassword
            );

            adminLoggedIn = true;

            // 6. ADMINISTRATOR PRONALAZI PENDING ZAHTEV
            await leavePage.OpenLeaveListAsync();

            await leavePage.SearchLeaveRequestAsync(
                TestSettings.TestLeaveDate,
                TestSettings.EssEmployeeName,
                "Pending Approval"
            );

            var pendingRow =
                leavePage.LeaveRequestRow(comment);

            await Expect(pendingRow)
                .ToBeVisibleAsync();

            await Expect(pendingRow)
                .ToContainTextAsync("Pending Approval");

            // 7. ADMINISTRATOR ODOBRAVA ZAHTEV
            await leavePage.ApproveLeaveAsync(comment);

            await Expect(leavePage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            // 8. PROVERA DA JE STATUS SADA SCHEDULED
            await leavePage.OpenLeaveListAsync();

            await leavePage.SearchLeaveRequestAsync(
                TestSettings.TestLeaveDate,
                TestSettings.EssEmployeeName,
                "Scheduled"
            );

            var scheduledRow =
                leavePage.LeaveRequestRow(comment);

            await Expect(scheduledRow)
                .ToBeVisibleAsync();

            await Expect(scheduledRow)
                .ToContainTextAsync("Scheduled");

            await Expect(scheduledRow)
                .ToContainTextAsync("24.00");

            // 9. ČIŠĆENJE: OTKAZUJEMO ZAHTEV
            await leavePage.CancelLeaveAsync(comment);

            await Expect(leavePage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            // Zahtev je uspešno otkazan, pa finally više
            // ne mora da pokušava dodatno čišćenje.
            leaveRequestCreated = false;

            // 10. PROVERA STATUSA I VRAĆENOG STANJA
            await leavePage.OpenLeaveListAsync();

            await leavePage.SearchLeaveRequestAsync(
                TestSettings.TestLeaveDate,
                TestSettings.EssEmployeeName,
                "Cancelled"
            );

            var cancelledRow =
                leavePage.LeaveRequestRow(comment);

            await Expect(cancelledRow)
                .ToBeVisibleAsync();

            await Expect(cancelledRow)
                .ToContainTextAsync("Cancelled");

            // Odjavljujemo administratora i ponovo prijavljujemo ESS korisnika.
            await loginPage.LogoutAsync();

            await loginPage.LoginAsync(
                TestSettings.EssUsername,
                TestSettings.EssPassword
            );

            adminLoggedIn = false;

            // Na Apply formi proveravamo stvarno trenutno stanje dana.
            await leavePage.OpenApplyLeaveAsync();

            await leavePage.SelectApplyLeaveTypeAsync(
                TestSettings.TestLeaveType
            );

            await Expect(
                leavePage.LeaveBalance(
                    TestSettings.TestLeaveEntitlementDays
                )
            ).ToBeVisibleAsync();
        }
        finally
        {
            // Ako test padne nakon kreiranja zahteva,
            // pokušavamo da ga pronađemo i otkažemo.
            if (leaveRequestCreated)
            {
                await CleanupEssLeaveRequestAsync(
                    loginPage,
                    leavePage,
                    TestSettings.TestLeaveDate,
                    TestSettings.EssEmployeeName,
                    comment,
                    adminLoggedIn
                );
            }
        }
    }

    [Test]
    public async Task TC_LEAVE_PARTIAL_001_ApplyAndCancelHalfDay()
    {
        var loginPage = new LoginPage(Page);
        var leavePage = new LeavePage(Page);

        // Jedinstveni komentar razlikuje zahtev svakog pokretanja.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var comment = $"QA half day {uniqueCode}";

        // Koristimo poseban radni dan da se ne meša
        // sa testom celodnevnog odsustva.
        var halfDayDate = "2026-10-20";

        var leaveRequestCreated = false;

        try
        {
            // Prijavljujemo ESS korisnika.
            await loginPage.OpenAsync();

            await loginPage.LoginAsync(
                TestSettings.EssUsername,
                TestSettings.EssPassword
            );

            // Otvaramo Apply formu.
            await leavePage.OpenApplyLeaveAsync();

            await Expect(leavePage.ApplyLeaveHeading)
                .ToBeVisibleAsync();

            // Podnosimo zahtev za jutarnju polovinu dana.
            await leavePage.ApplyForHalfDayLeaveAsync(
                TestSettings.TestLeaveType,
                halfDayDate,
                "Half Day - Morning",
                comment
            );

            // Od ovog trenutka finally mora pokušati čišćenje.
            leaveRequestCreated = true;

            await Expect(leavePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            // Proveravamo zahtev u My Leave listi.
            await leavePage.OpenMyLeaveAsync();

            var halfDayRow =
                leavePage.LeaveRequestRow(comment);

            await Expect(halfDayRow)
                .ToBeVisibleAsync();

            await Expect(halfDayRow)
                .ToContainTextAsync("Pending Approval");

            // Zahtev mora koristiti pola dana.
            await Expect(halfDayRow)
                .ToContainTextAsync("0.50");

            // Stanje se smanjuje sa 25.00 na 24.50.
            await Expect(halfDayRow)
                .ToContainTextAsync("24.50");

            // ESS korisnik otkazuje sopstveni zahtev.
            await leavePage.CancelOwnLeaveAsync(comment);

            await Expect(leavePage.SuccessfullyUpdatedMessage)
                .ToBeVisibleAsync();

            leaveRequestCreated = false;

            // Status zahteva treba da bude Cancelled.
            await Expect(halfDayRow)
                .ToContainTextAsync("Cancelled");

            // Ponovo otvaramo Apply i proveravamo vraćenih 25 dana.
            await leavePage.OpenApplyLeaveAsync();

            await leavePage.SelectApplyLeaveTypeAsync(
                TestSettings.TestLeaveType
            );

            await Expect(
                leavePage.LeaveBalance(
                    TestSettings.TestLeaveEntitlementDays
                )
            ).ToBeVisibleAsync();
        }
        finally
        {
            // Ako test padne pre redovnog otkazivanja,
            // zahtev se automatski otkazuje.
            if (leaveRequestCreated)
            {
                await CleanupOwnLeaveRequestAsync(
                    leavePage,
                    comment
                );
            }
        }
    }

    [Test]
    public async Task TC_LEAVE_HOLIDAY_001_CreateAndDeleteHoliday()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        // Jedinstveni naziv sprečava duplikate pri novom pokretanju.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        var holidayName = $"QA Holiday {uniqueCode}";
        var holidayDate = "2026-12-29";
        var holidayCreated = false;

        try
        {
            // Otvaramo Holidays listu.
            await leavePage.OpenHolidaysAsync();

            await Expect(leavePage.HolidaysHeading)
                .ToBeVisibleAsync();

            // Otvaramo Add Holiday formu.
            await leavePage.OpenAddHolidayFormAsync();

            await Expect(leavePage.AddHolidayHeading)
                .ToBeVisibleAsync();

            // Kreiramo privremeni celodnevni praznik.
            await leavePage.CreateHolidayAsync(
                holidayName,
                holidayDate,
                "Full Day"
            );

            // Od ovog trenutka finally mora obrisati praznik
            // ako test padne u nekom sledećem koraku.
            holidayCreated = true;

            await Expect(leavePage.SuccessfullySavedMessage)
                .ToBeVisibleAsync();

            var holidayRow =
                leavePage.HolidayRow(holidayName);

            // Proveravamo naziv, datum i trajanje praznika.
            await Expect(holidayRow)
                .ToBeVisibleAsync();

            await Expect(holidayRow)
                .ToContainTextAsync(holidayDate);

            await Expect(holidayRow)
                .ToContainTextAsync("Full Day");

            // Brišemo privremeni praznik.
            await leavePage.DeleteHolidayAsync(holidayName);

            holidayCreated = false;

            await Expect(leavePage.SuccessfullyDeletedMessage)
                .ToBeVisibleAsync();

            await Expect(leavePage.HolidayRow(holidayName))
                .ToHaveCountAsync(0);
        }
        finally
        {
            // Čišćenje se izvršava samo ako praznik nije
            // obrisan tokom redovnog toka testa.
            if (holidayCreated)
            {
                await CleanupHolidayAsync(
                    leavePage,
                    holidayName
                );
            }
        }
    }

    [Test]
    public async Task TC_LEAVE_REPORT_001_AdminCanOpenEntitlementsReport()
    {
        var leavePage = await LoginAndOpenLeaveListAsync();

        // Otvaramo administratorski Leave izveštaj.
        await leavePage.OpenLeaveEntitlementsReportAsync();

        // Proveravamo da je otvorena odgovarajuća forma.
        await Expect(leavePage.LeaveEntitlementsReportHeading)
            .ToBeVisibleAsync();

        // Proveravamo da je učitana glavna funkcija forme.
        await Expect(leavePage.GenerateReportButton)
            .ToBeVisibleAsync();
    }
}