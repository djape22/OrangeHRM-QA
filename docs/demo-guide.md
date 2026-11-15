# Uputstvo za demonstraciju projekta

Ovaj dokument predstavlja predloženi redosled demonstracije projekta
„Projektovanje i automatizacija testiranja na primeru aplikacije OrangeHRM“.

Sve lokalne komande izvršavaju se iz korenskog direktorijuma projekta:

```powershell
cd C:\Users\predr\OrangeHRM-QA
```

## 1. Predstavljanje projekta

Cilj projekta je prikaz kompletnog QA procesa nad OrangeHRM 5.9
aplikacijom:

- planiranje i projektovanje testiranja;
- ručno testiranje;
- automatizacija UI i API testova;
- priprema ponovljivih testnih podataka;
- izvršavanje testova u CI okruženju;
- evidentiranje i analiza rezultata.

Automatizacija je izrađena pomoću C#, .NET 10, Playwright i NUnit
tehnologija. Aplikacija i MariaDB baza pokreću se pomoću Docker
Compose-a, dok se CI izvršavanje obavlja preko GitHub Actions-a.

## 2. Pokretanje lokalnog okruženja

Preduslovi:

- instaliran i pokrenut Docker Desktop;
- instaliran .NET 10 SDK;
- podešena lokalna konfiguracija koju koristi TestSettings;
- instaliran Playwright Chromium;
- postojeća i završena lokalna instalacija OrangeHRM aplikacije.

Pokrenuti kontejnere i proveriti njihov status:

```powershell
docker compose up -d
docker compose ps
```

Otvoriti aplikaciju:

```powershell
Start-Process http://localhost:8080
```

Proveriti da je stranica za prijavljivanje dostupna.

Napomena: pokretanje kontejnera nije isto što i instaliranje
OrangeHRM aplikacije. Ova demonstracija koristi već pripremljenu
lokalnu instalaciju.

## 3. Priprema automatizacije

Obnoviti zavisnosti i izgraditi rešenje:

```powershell
dotnet restore .\automation\OrangeHRM.Automation\OrangeHRM.Automation.slnx
dotnet build .\automation\OrangeHRM.Automation\OrangeHRM.Automation.slnx --configuration Release --no-restore
```

Ako Chromium nije instaliran ili je Playwright ažuriran:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\automation\OrangeHRM.Automation\bin\Release\net10.0\playwright.ps1 install chromium
```

Pre nastavka proveriti da lokalna konfiguracija koristi adresu
http://localhost:8080 i odgovarajuće test naloge.

## 4. Priprema testnih podataka — provisioning

Pokrenuti provisioning projekat:

```powershell
dotnet run --project .\automation\OrangeHRM.Provisioning\OrangeHRM.Provisioning.csproj --configuration Release
```

Provisioning se prijavljuje administratorskim nalogom i priprema:

- radno mesto i status zaposlenja;
- organizacionu jedinicu;
- stalne test zaposlene;
- radne podatke i supervizora testnog zaposlenog;
- ESS korisnički nalog;
- početak radne nedelje za timesheet evidenciju;
- kupca, projekat i projektnu aktivnost;
- odobren timesheet sa 40 sati za period 05–11.10.2026;
- godišnji period odsustva;
- vrstu odsustva i pripadajuća prava za test zaposlene;
- Claim događaj i vrstu troška.

Prikazati poruke iz terminala koje pokazuju da je podatak kreiran,
da već postoji ili da je konfiguracija ažurirana.

Provisioning je projektovan za ponovljeno izvršavanje:
postojeće zapise proverava pre kreiranja, a određene postavke
usklađuje sa očekivanim vrednostima.

Ako provisioning ne uspe, prvo analizirati grešku i stanje
aplikacije, a zatim nastaviti sa testovima kada su preduslovi ispunjeni.

## 5. Dokumentacija i primer ručnog testa

Prikazati:

- test plan i obim testiranja;
- prioritete i rizike;
- jedan pozitivan i jedan negativan test slučaj;
- zabeležene rezultate i povezane dokaze.

Kao kratak primer u aplikaciji prikazati:

1. Pokušaj prijavljivanja neispravnim podacima.
2. Poruku o neuspešnoj prijavi.
3. Prijavljivanje ispravnim test nalogom.
4. Pristup aplikaciji i odjavljivanje.

Objasniti razliku između očekivanog i stvarnog rezultata.

## 6. Lokalno izvršavanje automatizovanih testova

Pokrenuti kompletnu automatizovanu testnu kolekciju i sačuvati
TRX izveštaj:

```powershell
dotnet test .\automation\OrangeHRM.Automation\OrangeHRM.Automation.csproj --configuration Release --no-build --logger "trx;LogFileName=orangehrm-demo.trx" --results-directory .\TestResults
```

Opcija --no-build koristi prethodno izgrađenu Release verziju.
Ako je kod promenjen, ponoviti build pre izvršavanja.

Po završetku prikazati:

- ukupan broj testova;
- broj uspešnih testova;
- broj neuspešnih i preskočenih testova;
- trajanje izvršavanja;
- putanju do TRX izveštaja.

Prikazati sačuvani izveštaj:

```powershell
Get-ChildItem .\TestResults
```

Završni rezultat dokumentovan u projektu:

- ukupno: 115 testova;
- uspešno: 115;
- neuspešno: 0;
- preskočeno: 0.

Rezultat novog izvršavanja prikazati prema stvarnom izlazu
iz terminala i uporediti ga sa dokumentovanim rezultatom.

## 7. Objašnjenje UI i API automatizacije

Otvoriti jedan UI test i pokazati:

- pripremu početnog stanja;
- upotrebu Page Object klasa;
- pronalaženje elemenata i izvršavanje akcija;
- provere očekivanog ponašanja.

Otvoriti jedan API test i pokazati:

- HTTP metodu i putanju zahteva;
- autentifikaciju koju test koristi;
- očekivani statusni kod;
- provere sadržaja odgovora.

Objasniti da UI test proverava ponašanje kroz korisnički
interfejs, dok API test proverava zahteve i odgovore aplikacije.

## 8. Demonstracija GitHub Actions CI pipeline-a

Otvoriti Actions stranicu repozitorijuma:

https://github.com/djape22/OrangeHRM-QA/actions

Workflow je definisan u fajlu:

.github/workflows/ci.yml

Automatski se pokreće:

- slanjem promena na granu main;
- otvaranjem ili ažuriranjem pull request-a prema grani main.

Može se pokrenuti i ručno opcijom Run workflow.

Prikazati prethodno završeno uspešno izvršavanje i objasniti korake:

1. Preuzimanje repozitorijuma.
2. Priprema .NET SDK-a 10.0.302.
3. Obnavljanje zavisnosti i Release build.
4. Instalacija Chromium-a i sistemskih zavisnosti.
5. Pokretanje izolovanog Docker okruženja.
6. Instalacija čiste OrangeHRM instance.
7. Priprema testnih podataka.
8. Izvršavanje kompletne automatizovane kolekcije.
9. Čuvanje TRX rezultata kao artefakta.
10. Prikaz Docker logova u slučaju greške.
11. Uklanjanje CI kontejnera i volumena.

Lokalno okruženje koristi port 8080, a CI okruženje port 8081.

Lozinke za CI preuzimaju se iz GitHub Secrets-a.

Artefakt sa rezultatima zove se orangehrm-test-results
i čuva se 14 dana. Za demonstraciju izabrati izvršavanje
čiji je artefakt još dostupan.

Pipeline prikazuje kontinuiranu integraciju i automatizovano
testiranje. Ne uključuje produkciono postavljanje aplikacije.

## 9. Prikaz završnih rezultata i dokaza

Otvoriti završni QA izveštaj i evidence/README.md.

Prikazati dokaze:

- evidence/test-results/automated-tests-115-pass-local.png
- evidence/ci/CI_final_workflow_passed.png
- evidence/ci/CI_115_tests_passed.png

Objasniti povezanost između testova, rezultata i dokaza.

Uspešan prolazak 115 testova potvrđuje da su provereni scenariji
zadovoljili očekivanja u konkretnom izvršavanju. Ne predstavlja
garanciju da aplikacija nema drugih grešaka.

## 10. Ograničenja i ponovljivost

Pre demonstracije proveriti datume u testnim podacima.

Provisioning koristi fiksni timesheet period 05–11.10.2026,
a CI konfiguracija navodi datum odsustva 16.11.2026.

Ovi datumi su deo testnog skupa. Pri kasnijem izvršavanju
proveriti da li i dalje odgovaraju pravilima testiranih scenarija.

Testovi koriste sintetičke podatke i namensko testno okruženje.

## 11. Završno izlaganje

„Projekat prikazuje povezan QA proces: planiranje, ručno testiranje,
UI i API automatizaciju, pripremu testnih podataka i CI izvršavanje.

Priprema podataka omogućava ponavljanje testova, dok izvršavanje
u čistom CI okruženju proverava da rezultat ne zavisi samo od
stanja lokalnog računara.

Završno dokumentovano izvršavanje obuhvata 115 uspešnih testova.
Dokumentacija, izvorni kod i dokazi omogućavaju pregled i
ponavljanje postupka.“

## 12. Rezervni plan za demonstraciju

Ako aplikacija ili mreža nisu dostupne:

- prikazati prethodno sačuvane dokaze;
- prikazati izvorni kod i konfiguraciju pipeline-a;
- jasno navesti da su prikazani rezultati iz ranijeg izvršavanja;
- objasniti kako bi se tehnički problem dalje istražio.

Posle demonstracije lokalni kontejneri mogu se zaustaviti
bez brisanja podataka:

```powershell
docker compose stop
```