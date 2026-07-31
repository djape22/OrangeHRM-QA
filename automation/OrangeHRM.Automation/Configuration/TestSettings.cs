namespace OrangeHRM.Automation.Configuration;

public static class TestSettings
{
    static TestSettings()
    {
        DotNetEnv.Env
            .NoClobber()
            .TraversePath()
            .Load();
    }

    public static string BaseUrl =>
        GetRequired("ORANGEHRM_BASE_URL");

    public static string AdminUsername =>
        GetRequired("ORANGEHRM_ADMIN_USERNAME");

    public static string AdminPassword =>
        GetRequired("ORANGEHRM_ADMIN_PASSWORD");

    public static string TestEmployeeName =>
    GetRequired("ORANGEHRM_TEST_EMPLOYEE_NAME");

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
}
//klasa koja bezbedno učitava te vrednosti iz .env fajla.
/*traži .env kroz trenutni i roditeljske foldere;
čita URL, username i password;
prekida test jasnom greškom ako vrednost nedostaje;
NoClobber() omogućava da buduće GitHub promenljive imaju prednost nad lokalnim .env vrednostima. DotNetEnv dokumentacija*/