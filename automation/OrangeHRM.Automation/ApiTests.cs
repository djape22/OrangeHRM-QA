using Microsoft.Playwright.NUnit;
using Microsoft.Testing.Platform.Extensions.Messages;
using NUnit.Framework;
using OrangeHRM.Automation.Configuration;
using OrangeHRM.Automation.Pages;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OrangeHRM.Automation;

[TestFixture]
public class ApiTests : PageTest
{
    // Prijavljuje administratora kroz UI.
    // Browser zatim čuva autorizovanu sesiju.
    private async Task LoginAsync()
    {
        await Page.GotoAsync(TestSettings.BaseUrl);

        var loginPage = new LoginPage(Page);

        await loginPage.LoginAsync(
            TestSettings.AdminUsername,
            TestSettings.AdminPassword
        );

        // Čekamo da se prijavljivanje potpuno završi
        // i da administratorska sesija postane aktivna.
        await Page.WaitForURLAsync(
            "**/dashboard/index",
            new()
            {
                Timeout = 10000
            }
        );
    }

    [Test]
    public async Task TC_API_PIM_001_AuthenticatedAdminCanGetEmployees()
    {
        // Arrange: prijavljujemo administratora.
        //Iz Request URL-a uzeli smo API adresu i sačuvali je u promenljivu: var endpoint = ...
        await LoginAsync();

        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees" +
            "?limit=50" +
            "&offset=0" +
            "&model=detailed" +
            "&includeEmployees=onlyCurrent" +
            "&sortField=employee.firstName" +
            "&sortOrder=ASC";

        // Act: direktno šaljemo GET zahtev API-ju.
        //Proveravamo da endpoint uopšte može da se pozove.
        var response =
            await Page.APIRequest.GetAsync(endpoint);

        // Assert: zahtev je uspešan.
        //Dokazuje da server nije vratio grešku poput 401, 404 ili 500.
        Assert.That(response.Status, Is.EqualTo(200));
        Assert.That(response.Ok, Is.True);

        // Proveravamo da je odgovor JSON.
        //Server bi greškom mogao da vrati HTML login stranicu, iako očekujemo podatke.
        Assert.That(
            response.Headers.TryGetValue(
                "content-type",
                out var contentType
            ),
            Is.True
        );

        Assert.That(
            contentType,
            Does.Contain("application/json")
        );

        // Pretvaramo odgovor u JSON objekat.
        //Tako C# više ne vidi odgovor kao običan tekst, već može da čita njegove elemente.
        var json = await response.JsonAsync();

        Assert.That(json.HasValue, Is.True);

        var root = json!.Value;

        // Proveravamo da postoji data lista.
        //OrangeHRM API ugovor kaže da se zaposleni nalaze u svojstvu data.
        Assert.That(
            root.TryGetProperty("data", out var data),
            Is.True
        );

        //data može da postoji, ali da bude pogrešnog tipa, na primer tekst ili jedan objekat.
        Assert.That(
            data.ValueKind,
            Is.EqualTo(JsonValueKind.Array)
        );

        // Očekujemo najmanje jednog zaposlenog.
        //Znamo da u sistemu postoje zaposleni, pa prazan rezultat ne bi bio očekivan.
        Assert.That(
            data.GetArrayLength(),
            Is.GreaterThan(0)
        );
    }

    [Test]
    public async Task TC_API_PIM_002_UnauthenticatedRequestIsRejected()
    {
        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees" +
            "?limit=50" +
            "&offset=0";

        // Pravimo potpuno odvojen API context.
        // On nema Cookie prijavljenog administratora.
        var anonymousRequest =
            await Playwright.APIRequest.NewContextAsync();

        try
        {
            // Šaljemo zahtev bez prijavljivanja.
            var response =
                await anonymousRequest.GetAsync(endpoint);

            // Neprijavljeni korisnik ne sme dobiti podatke.
            Assert.That(
                response.Status,
                Is.AnyOf(401, 403)
            );

            Assert.That(response.Ok, Is.False);
        }
        finally
        {
            // Oslobađamo resurse API context-a.
            await anonymousRequest.DisposeAsync();
        }
    }

    [Test]
    public async Task TC_API_PIM_003_EmployeeResponseHasExpectedData()
    {
        // Arrange
        await LoginAsync();

        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees" +
            "?limit=50" +
            "&offset=0" +
            "&model=detailed" +
            "&includeEmployees=onlyCurrent";

        // Act
        var response =
            await Page.APIRequest.GetAsync(endpoint);

        Assert.That(response.Status, Is.EqualTo(200));

        var json = await response.JsonAsync();

        Assert.That(json.HasValue, Is.True);

        var data =
            json!.Value.GetProperty("data");

        // Tražimo zaposlenog prema jedinstvenom Employee ID-u.
        JsonElement? expectedEmployee = null;

        foreach (var employee in data.EnumerateArray())
        {
            var employeeId =
                employee.GetProperty("employeeId").GetString();

            if (employeeId == "QA-ESS-002")
            {
                expectedEmployee = employee;
                break;
            }
        }

        // Proveravamo da je zaposleni pronađen.
        Assert.That(expectedEmployee.HasValue, Is.True);

        var foundEmployee = expectedEmployee!.Value;

        // Proveravamo osnovne podatke.
        Assert.That(
            foundEmployee.GetProperty("firstName").GetString(),
            Is.EqualTo("Ana")
        );

        Assert.That(
            foundEmployee.GetProperty("middleName").GetString(),
            Is.EqualTo("Marija")
        );

        Assert.That(
            foundEmployee.GetProperty("lastName").GetString(),
            Is.EqualTo("Tester")
        );

        Assert.That(
            foundEmployee.GetProperty("empNumber").GetInt32(),
            Is.GreaterThan(0)
        );

        // Aktivni zaposleni nema termination ID.
        Assert.That(
            foundEmployee.GetProperty("terminationId").ValueKind,
            Is.EqualTo(JsonValueKind.Null)
        );

        // Proveravamo da postoje složenija polja.
        Assert.That(
            foundEmployee.GetProperty("jobTitle").ValueKind,
            Is.EqualTo(JsonValueKind.Object)
        );

        Assert.That(
            foundEmployee.GetProperty("supervisors").ValueKind,
            Is.EqualTo(JsonValueKind.Array)
        );
    }

    [Test]
    public async Task TC_API_PIM_004_LimitParameterRestrictsResultCount()
    {
        // Arrange
        //Sada proveravamo da API poštuje parametar limit i da server pravilno obradjuje parametre.
        await LoginAsync();

        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees" +
            "?limit=1" +
            "&offset=0" +
            "&model=detailed" +
            "&includeEmployees=onlyCurrent";

        // Act
        var response =
            await Page.APIRequest.GetAsync(endpoint);

        // Assert
        Assert.That(response.Status, Is.EqualTo(200));

        var json = await response.JsonAsync();

        Assert.That(json.HasValue, Is.True);

        var data =
            json!.Value.GetProperty("data");

        Assert.That(
            data.ValueKind,
            Is.EqualTo(JsonValueKind.Array)
        );

        // Tražili smo najviše jedan zapis.
        Assert.That(
            data.GetArrayLength(),
            Is.EqualTo(1)
        );
    }

    //Ovim proveravamo da endpoint za konkretnog zaposlenog vraća tačan identitet i očekivanu strukturu ličnih podataka.
    [Test]
    public async Task TC_API_PIM_005_EmployeePersonalDetailsAreReturned()
    {
        // Arrange
        await LoginAsync();

        // Prvo pronalazimo stvarni interni empNumber zaposlenog.
        var employeesEndpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees" +
            "?limit=50" +
            "&offset=0" +
            "&model=detailed" +
            "&includeEmployees=onlyCurrent";

        var employeesResponse =
            await Page.APIRequest.GetAsync(employeesEndpoint);

        Assert.That(employeesResponse.Status, Is.EqualTo(200));

        var employeesJson =
            await employeesResponse.JsonAsync();

        Assert.That(employeesJson.HasValue, Is.True);

        var employees =
            employeesJson!.Value.GetProperty("data");

        int? employeeNumber = null;

        foreach (var employee in employees.EnumerateArray())
        {
            if (employee.GetProperty("employeeId").GetString() ==
                TestSettings.TestEmployeeId)
            {
                employeeNumber =
                    employee.GetProperty("empNumber").GetInt32();

                break;
            }
        }

        Assert.That(employeeNumber.HasValue, Is.True);

        var endpoint =
            $"{TestSettings.BaseUrl}" +
            $"/web/index.php/api/v2/pim/employees/" +
            $"{employeeNumber.Value}/personal-details";

        // Act
        var response =
            await Page.APIRequest.GetAsync(endpoint);

        // Assert: endpoint je uspešno odgovorio.
        Assert.That(response.Status, Is.EqualTo(200));
        Assert.That(response.Ok, Is.True);

        var json = await response.JsonAsync();

        Assert.That(json.HasValue, Is.True);

        var root = json!.Value;

        Assert.That(
            root.TryGetProperty("data", out var data),
            Is.True
        );

        Assert.That(
            data.ValueKind,
            Is.EqualTo(JsonValueKind.Object)
        );

        // Proveravamo identitet zaposlenog.
        Assert.That(
            data.GetProperty("empNumber").GetInt32(),
            Is.EqualTo(employeeNumber.Value)
        );

        Assert.That(
            data.GetProperty("employeeId").GetString(),
            Is.EqualTo("QA0001")
        );

        Assert.That(
            data.GetProperty("firstName").GetString(),
            Is.EqualTo("QA")
        );

        Assert.That(
            data.GetProperty("middleName").GetString(),
            Is.EqualTo("Automation")
        );

        Assert.That(
            data.GetProperty("lastName").GetString(),
            Is.EqualTo("Employee")
        );

        // Aktivni zaposleni nema termination zapis.
        Assert.That(
            data.GetProperty("terminationId").ValueKind,
            Is.EqualTo(JsonValueKind.Null)
        );

        // Nationality mora biti JSON objekat,
        // čak i kada još nema izabranu vrednost.
        Assert.That(
            data.GetProperty("nationality").ValueKind,
            Is.EqualTo(JsonValueKind.Object)
        );
    }

    //Ovim proveravamo da server ne vraća lažno uspešan odgovor za zaposlenog koji ne postoji.
    [Test]
    public async Task TC_API_PIM_006_NonexistentEmployeeIsRejected()
    {
        // Arrange
        await LoginAsync();

        // Koristimo ID koji ne postoji u našem testnom sistemu.
        var endpoint =
            $"{TestSettings.BaseUrl}" +
            "/web/index.php/api/v2/pim/employees/999999/personal-details";

        // Act
        var response =
            await Page.APIRequest.GetAsync(endpoint);

        // OrangeHRM vraća 422 kada zaposleni sa datim ID-em ne postoji.
        Assert.That(
            response.Status,
                 Is.EqualTo(422)
        );

        Assert.That(response.Ok, Is.False);

        // Proveravamo da je i odgovor o grešci JSON.
        Assert.That(
            response.Headers.TryGetValue(
                "content-type",
                out var contentType
            ),
            Is.True
        );

        Assert.That(
            contentType,
            Does.Contain("application/json")
        );
    }

    //Ovaj test proverava validaciju ulaznih podataka. Parametar: limit=invalid. Nije broj, pa API ne treba da ga prihvati
    [Test]
    public async Task TC_API_PIM_007_InvalidLimitParameterIsRejected()
    {
        // Arrange
        await LoginAsync();

        // limit očekuje broj, a šaljemo tekst.
        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees" +
            "?limit=invalid" +
            "&offset=0";

        // Act
        var response =
            await Page.APIRequest.GetAsync(endpoint);

        // Assert: server treba da odbije neispravan parametar.
        Assert.That(
            response.Status,
            Is.EqualTo(422)
        );

        Assert.That(response.Ok, Is.False);

        // Odgovor o grešci treba da bude JSON.
        Assert.That(
            response.Headers.TryGetValue(
                "content-type",
                out var contentType
            ),
            Is.True
        );

        Assert.That(
            contentType,
            Does.Contain("application/json")
        );
    }

    //Ovaj test proverava da svako ime dolazi pre sledećeg po abecednom redosledu.
    [Test]
    public async Task TC_API_PIM_008_EmployeesAreSortedByFirstNameAscending()
    {
        // Arrange
        await LoginAsync();

        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees" +
            "?limit=50" +
            "&offset=0" +
            "&model=detailed" +
            "&includeEmployees=onlyCurrent" +
            "&sortField=employee.firstName" +
            "&sortOrder=ASC";

        // Act
        var response =
            await Page.APIRequest.GetAsync(endpoint);

        // Assert
        Assert.That(response.Status, Is.EqualTo(200));

        var json = await response.JsonAsync();

        Assert.That(json.HasValue, Is.True);

        var data =
            json!.Value.GetProperty("data");

        Assert.That(
            data.GetArrayLength(),
            Is.GreaterThan(1)
        );

        var firstNames = new List<string>();

        foreach (var employee in data.EnumerateArray())
        {
            var firstName =
                employee.GetProperty("firstName").GetString();

            Assert.That(firstName, Is.Not.Null);

            firstNames.Add(firstName!);
        }

        // Proveravamo svaki susedni par imena.
        for (var index = 0;
             index < firstNames.Count - 1;
             index++)
        {
            var comparison = string.Compare(
                firstNames[index],
                firstNames[index + 1],
                StringComparison.OrdinalIgnoreCase
            );

            Assert.That(
                comparison,
                Is.LessThanOrEqualTo(0),
                $"Imena nisu sortirana: " +
                $"{firstNames[index]} je ispred " +
                $"{firstNames[index + 1]}."
            );
        }
    }

    //test proverava da administrator može preko POST API zahteva da kreira zaposlenog i da server vrati ispravne podatke i automatski brise zaposlene.
    [Test]
    public async Task TC_API_PIM_009_AuthenticatedAdminCanCreateEmployee()
    {
        // Arrange: prijavljujemo administratora
        // da dobijemo autorizovanu sesiju.
        await LoginAsync();

        // Employee ID prima najviše 10 karaktera:
        // "API-" + 6 karaktera GUID-a = ukupno 10.
        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..6]
            .ToUpperInvariant();

        var employeeId = $"API-{uniqueCode}";
        var lastName = $"Test {uniqueCode}";

        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees";

        var requestBody = new
        {
            firstName = "QA",
            middleName = "API",
            lastName,
            employeeId,
            empPicture = (string?)null
        };

        // Ovde ćemo sačuvati interni ID zaposlenog
        // kako bismo ga obrisali u finally bloku.
        int? createdEmployeeNumber = null;

        try
        {
            // Act: šaljemo POST zahtev za kreiranje zaposlenog.
            var response = await Page.APIRequest.PostAsync(
                endpoint,
                new()
                {
                    DataObject = requestBody
                }
            );

            // Assert: zahtev je uspešno obrađen.
            Assert.That(response.Status, Is.EqualTo(200));
            Assert.That(response.Ok, Is.True);

            Assert.That(
                response.Headers["content-type"],
                Does.Contain("application/json")
            );

            // Pretvaramo odgovor servera u JSON objekat.
            var responseJson = await response.JsonAsync();

            Assert.That(
                responseJson.HasValue,
                Is.True,
                "API odgovor nije sadržao JSON."
            );

            var data = responseJson!.Value
                .GetProperty("data");

            // Čuvamo empNumber za kasniji cleanup.
            createdEmployeeNumber = data
                .GetProperty("empNumber")
                .GetInt32();

            // Proveravamo podatke koje je server sačuvao i vratio.
            Assert.That(
                createdEmployeeNumber.Value,
                Is.GreaterThan(0)
            );

            Assert.That(
                data.GetProperty("firstName").GetString(),
                Is.EqualTo("QA")
            );

            Assert.That(
                data.GetProperty("middleName").GetString(),
                Is.EqualTo("API")
            );

            Assert.That(
                data.GetProperty("lastName").GetString(),
                Is.EqualTo(lastName)
            );

            Assert.That(
                data.GetProperty("employeeId").GetString(),
                Is.EqualTo(employeeId)
            );

            Assert.That(
                data.GetProperty("terminationId").ValueKind,
                Is.EqualTo(JsonValueKind.Null)
            );

            TestContext.Progress.WriteLine(
                $"Kreiran zaposleni: {employeeId}, " +
                $"empNumber: {createdEmployeeNumber.Value}"
            );
        }
        finally
        {
            // Cleanup se izvršava i kada neka provera u testu padne.
            if (createdEmployeeNumber.HasValue)
            {
                await Page.APIRequest.DeleteAsync(
                    endpoint,
                    new()
                    {
                        DataObject = new
                        {
                            ids = new[]
                            {
                            createdEmployeeNumber.Value
                            }
                        }
                    }
                );

                TestContext.Progress.WriteLine(
                    $"Obrisan testni zaposleni: " +
                    $"{createdEmployeeNumber.Value}"
                );
            }
        }
    }

    //Ovaj test radi ceo bezbedan ciklus:
    //1. kreira svog testnog zaposlenog;
    //2. pamti njegov empNumber;
    //3. briše baš tog zaposlenog;
    //4. proverava da DELETE vraća njegov ID;
    //5. proverava da obrisani zaposleni više nije dostupan;
    //6. izvršava cleanup ako test padne pre brisanja.
    [Test]
    public async Task TC_API_PIM_010_EmployeeCanBeDeleted()
    {
        await LoginAsync();

        var uniqueCode = Guid.NewGuid()
            .ToString("N")[..6]
            .ToUpperInvariant();

        var employeeId = $"API-{uniqueCode}";

        var endpoint =
            $"{TestSettings.BaseUrl}/web/index.php/api/v2/pim/employees";

        int? createdEmployeeNumber = null;
        var employeeDeleted = false;

        try
        {
            // Arrange: kreiramo zaposlenog namenjenog samo ovom testu.
            var createResponse = await Page.APIRequest.PostAsync(
                endpoint,
                new()
                {
                    DataObject = new
                    {
                        firstName = "QA",
                        middleName = "API",
                        lastName = $"Delete {uniqueCode}",
                        employeeId,
                        empPicture = (string?)null
                    }
                }
            );

            Assert.That(createResponse.Status, Is.EqualTo(200));

            var createJson = await createResponse.JsonAsync();

            Assert.That(
                createJson.HasValue,
                Is.True,
                "Kreiranje zaposlenog nije vratilo JSON."
            );

            createdEmployeeNumber = createJson!.Value
                .GetProperty("data")
                .GetProperty("empNumber")
                .GetInt32();

            Assert.That(
                createdEmployeeNumber.Value,
                Is.GreaterThan(0)
            );

            // Act: brišemo samo zaposlenog kreiranog u ovom testu.
            var deleteResponse = await Page.APIRequest.DeleteAsync(
                endpoint,
                new()
                {
                    DataObject = new
                    {
                        ids = new[]
                        {
                        createdEmployeeNumber.Value
                        }
                    }
                }
            );

            employeeDeleted = deleteResponse.Status == 200;

            // Assert: DELETE zahtev je uspešan.
            Assert.That(deleteResponse.Status, Is.EqualTo(200));
            Assert.That(deleteResponse.Ok, Is.True);

            Assert.That(
                deleteResponse.Headers["content-type"],
                Does.Contain("application/json")
            );

            var deleteJson = await deleteResponse.JsonAsync();

            Assert.That(
                deleteJson.HasValue,
                Is.True,
                "Brisanje zaposlenog nije vratilo JSON."
            );

            var deletedIds = deleteJson!.Value
                .GetProperty("data");

            Assert.That(
                deletedIds.EnumerateArray()
                    .Any(id =>
                        id.GetInt32() ==
                        createdEmployeeNumber.Value),
                Is.True,
                "API odgovor ne sadrži ID obrisanog zaposlenog."
            );

            // Dodatna provera: obrisani zaposleni više nije dostupan.
            var verifyEndpoint =
                $"{endpoint}/{createdEmployeeNumber.Value}/personal-details";

            var verifyResponse =
                await Page.APIRequest.GetAsync(verifyEndpoint);

            Assert.That(
                verifyResponse.Status,
                Is.EqualTo(422)
            );
        }
        finally
        {
            // Cleanup ako je test pao nakon kreiranja,
            // ali pre uspešnog brisanja.
            if (createdEmployeeNumber.HasValue &&
                !employeeDeleted)
            {
                await Page.APIRequest.DeleteAsync(
                    endpoint,
                    new()
                    {
                        DataObject = new
                        {
                            ids = new[]
                            {
                            createdEmployeeNumber.Value
                            }
                        }
                    }
                );
            }
        }
    }
}
