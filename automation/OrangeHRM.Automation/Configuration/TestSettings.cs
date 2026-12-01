namespace OrangeHRM.Automation.Configuration;

public static class TestSettings
{
    static TestSettings()
    {
        DotNetEnv.Env
            .NoClobber()
            .TraversePath()
            .Load();

        var runDateText = Environment.GetEnvironmentVariable("ORANGEHRM_TEST_RUN_DATE");
        var runDate = string.IsNullOrWhiteSpace(runDateText)
            ? DateOnly.FromDateTime(DateTime.UtcNow)
            : TestCalendar.Parse(runDateText, "ORANGEHRM_TEST_RUN_DATE");
        Calendar = new TestCalendar(runDate,
            Environment.GetEnvironmentVariable("ORANGEHRM_TEST_LEAVE_DATE"));
        Console.WriteLine($"Leave test date: {TestLeaveDate}");
        Console.WriteLine($"Half-day leave test date: {TestHalfDayLeaveDate}");
        Console.WriteLine($"Timesheet test period: {Calendar.TimesheetPeriod}");
    }

    public static TestCalendar Calendar { get; }

    public static string TestHalfDayLeaveDate =>
        TestCalendar.Iso(Calendar.HalfDayLeaveDate);

    // Trajni testni kupac za Time modul.
    public static string TestCustomerName =>
        GetRequired("ORANGEHRM_TEST_CUSTOMER_NAME");

    // Trajni projekat povezan sa testnim kupcem.
    public static string TestProjectName =>
        GetRequired("ORANGEHRM_TEST_PROJECT_NAME");

    // Aktivnost koju biramo prilikom unosa radnih sati.
    public static string TestProjectActivity =>
        GetRequired("ORANGEHRM_TEST_PROJECT_ACTIVITY");

    public static string BaseUrl =>
    GetRequired("ORANGEHRM_BASE_URL");

    public static string AdminUsername =>
    GetRequired("ORANGEHRM_ADMIN_USERNAME");

    public static string AdminPassword =>
    GetRequired("ORANGEHRM_ADMIN_PASSWORD");

    public static string TestEmployeeName =>
    GetRequired("ORANGEHRM_TEST_EMPLOYEE_NAME");

    public static string TestSupervisorName =>
    GetRequired("ORANGEHRM_TEST_SUPERVISOR_NAME");

    public static string TestEmployeeId =>
    GetRequired("ORANGEHRM_TEST_EMPLOYEE_ID");

    public static string TestJobTitle =>
    GetRequired("ORANGEHRM_TEST_JOB_TITLE");

    public static string TestSubUnit =>
    GetRequired("ORANGEHRM_TEST_SUB_UNIT");

    public static string TestLeaveType =>
    GetRequired("ORANGEHRM_TEST_LEAVE_TYPE");

    public static string TestLeaveEntitlementDays =>
    GetRequired("ORANGEHRM_TEST_LEAVE_ENTITLEMENT_DAYS");

    // Datum koji koristimo za automatizovano dodeljivanje odsustva.
    public static string TestLeaveDate =>
        TestCalendar.Iso(Calendar.LeaveDate);

    // Korisničko ime ESS zaposlenog koji podnosi zahtev.
    public static string EssUsername =>
        GetRequired("ORANGEHRM_ESS_USERNAME");

    // Lozinka ESS korisnika. Učitava se samo iz lokalnog .env fajla.
    public static string EssPassword =>
        GetRequired("ORANGEHRM_ESS_PASSWORD");

    // Puno ime zaposlenog povezano sa ESS nalogom.
    public static string EssEmployeeName =>
        GetRequired("ORANGEHRM_ESS_EMPLOYEE_NAME");
    private static string GetRequired(string variableName)
    {
        var value =
            Environment.GetEnvironmentVariable(variableName);  //Ovaj red trazi iz .env-a ORANGEHRM_ADMIN_PASSWORD=tvoja_lozinka

        if (string.IsNullOrWhiteSpace(value) ||
            value == "change_me")
        {
            throw new InvalidOperationException(
                $"Nedostaje obavezna promenljiva: {variableName}"
            );
        }

        return value;
    }

    public static string TestEmploymentStatus =>
    GetRequired("ORANGEHRM_TEST_EMPLOYMENT_STATUS");
}
//klasa koja bezbedno učitava te vrednosti iz .env fajla.
/*traži .env kroz trenutni i roditeljske foldere;
čita URL, username i password;
prekida test jasnom greškom ako vrednost nedostaje;
NoClobber() omogućava da buduće GitHub promenljive imaju prednost nad lokalnim .env vrednostima. DotNetEnv dokumentacija*/