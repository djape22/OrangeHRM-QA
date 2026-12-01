using System.Globalization;

namespace OrangeHRM.Automation.Configuration;

// Jedan kalendar dele provisioning i testovi. Datumi se računaju jednom po procesu.
public sealed class TestCalendar
{
    public DateOnly RunDate { get; }
    public DateOnly LeaveDate { get; }
    public DateOnly HalfDayLeaveDate { get; }
    public DateOnly TimesheetStart { get; }
    public DateOnly TimesheetEnd => TimesheetStart.AddDays(6);
    public int[] EntitlementYears => new[]
        { RunDate.Year, LeaveDate.Year, HalfDayLeaveDate.Year }.Distinct().Order().ToArray();
    public string TimesheetPeriod => $"{Iso(TimesheetStart)} to {Iso(TimesheetEnd)}";
    public string LeaveFilterFrom => Iso(new DateOnly(RunDate.Year, 1, 1));
    public string LeaveFilterTo => Iso(new DateOnly(EntitlementYears.Max(), 12, 31));
    // Privremeni praznik je subota u tekućoj godini: ne preklapa radne Leave datume.
    public string HolidayDate => Iso(NextSaturday(new DateOnly(RunDate.Year, 7, 1)));

    public TestCalendar(DateOnly runDate, string? configuredLeaveDate = null)
    {
        RunDate = runDate;
        var automaticDate = NextWorkday(runDate.AddDays(7));
        if (string.IsNullOrWhiteSpace(configuredLeaveDate) ||
            configuredLeaveDate == "auto" || configuredLeaveDate == "change_me")
        {
            LeaveDate = automaticDate;
        }
        else
        {
            var requested = Parse(configuredLeaveDate, "ORANGEHRM_TEST_LEAVE_DATE");
            // Stari .env više ne pretvara očekivani Scheduled status u Taken.
            LeaveDate = requested > runDate && IsWorkday(requested)
                ? requested : automaticDate;
            if (LeaveDate != requested)
                Console.WriteLine($"Leave date {configuredLeaveDate} is expired or a weekend; using {Iso(LeaveDate)}.");
        }
        if (LeaveDate.Year > runDate.Year + 1)
            throw new InvalidOperationException("Testni datum odsustva mora biti u tekućoj ili sledećoj godini.");

        HalfDayLeaveDate = NextWorkday(LeaveDate.AddDays(1));
        var daysSinceMonday = ((int)runDate.DayOfWeek + 6) % 7;
        TimesheetStart = runDate.AddDays(-daysSinceMonday - 7);
    }

    public static string Iso(DateOnly date) =>
        date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DateOnly Parse(string value, string variableName)
    {
        if (!DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
            throw new InvalidOperationException($"{variableName} mora imati format yyyy-MM-dd.");
        return date;
    }

    private static bool IsWorkday(DateOnly date) =>
        date.DayOfWeek is not DayOfWeek.Saturday and not DayOfWeek.Sunday;

    private static DateOnly NextWorkday(DateOnly date)
    {
        while (!IsWorkday(date)) date = date.AddDays(1);
        return date;
    }

    private static DateOnly NextSaturday(DateOnly date) =>
        date.AddDays(((int)DayOfWeek.Saturday - (int)date.DayOfWeek + 7) % 7);
}
