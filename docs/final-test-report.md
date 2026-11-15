# Konačni izveštaj o testiranju

## 1. Osnovni podaci

- Projekat: OrangeHRM QA Automation
- Aplikacija: OrangeHRM OS 5.9
- Datum završnog izvršavanja: 14.11.2026.
- Lokalno okruženje: Windows 11 i Docker Desktop
- CI okruženje: GitHub Actions, Ubuntu i Docker Compose
- Browser: Playwright Chromium
- Automatizacija: C#, .NET 10, Playwright i NUnit
- Baza podataka: MariaDB 10.11

## 2. Cilj testiranja

Cilj projekta bio je projektovanje i sprovođenje kompletnog QA procesa
nad OrangeHRM aplikacijom. Proces obuhvata planiranje testiranja, ručne
test slučajeve, automatizaciju korisničkog interfejsa, API testiranje,
pripremu test podataka, regresiono testiranje i automatsko izvršavanje
testova u GitHub Actions okruženju.

## 3. Obuhvaćeni moduli

Testiranjem su obuhvaćeni sledeći moduli i funkcionalnosti:

- Authentication i upravljanje sesijom;
- Admin i upravljanje korisnicima;
- PIM i upravljanje zaposlenima;
- Leave;
- Time, timesheet i izveštaji;
- Recruitment;
- My Info;
- Performance;
- Dashboard;
- Directory;
- Maintenance;
- Claim;
- Buzz;
- OrangeHRM REST API.

## 4. Vrste testiranja

U projektu su primenjene sledeće vrste testiranja:

- funkcionalno testiranje;
- pozitivni i negativni testovi;
- validacija obaveznih polja;
- testiranje graničnih vrednosti;
- testiranje korisničkih uloga i pristupa;
- UI automatizacija;
- API testiranje;
- smoke testiranje;
- regresiono testiranje;
- testiranje u lokalnom i CI okruženju.

## 5. Priprema test podataka

Poseban provisioning projekat automatski kreira ili proverava podatke
potrebne za izvršavanje testova:

- radno mesto i status zaposlenja;
- organizacionu jedinicu;
- test zaposlene;
- ESS korisnički nalog;
- poslovne podatke i nadređenog zaposlenog;
- kupca, projekat i projektnu aktivnost;
- odobren timesheet sa 40 radnih sati;
- Leave period, vrstu odsustva i entitlement dane;
- Claim događaj i vrstu troška.

Provisioning je idempotentan, što znači da se može izvršiti više puta
bez kreiranja duplikata.

## 6. CI proces

GitHub Actions pipeline automatski:

1. preuzima izvorni kod;
2. priprema .NET okruženje;
3. vraća zavisnosti i gradi solution;
4. instalira Playwright Chromium;
5. pokreće OrangeHRM i MariaDB kontejnere;
6. instalira čistu OrangeHRM instancu;
7. priprema test podatke;
8. izvršava kompletan automatizovani test paket;
9. čuva TRX rezultat kao artifact;
10. prikazuje Docker logove u slučaju greške;
11. uklanja privremene kontejnere i podatke.

CD nije implementiran jer projekat testira postojeću aplikaciju i ne
objavljuje novu verziju OrangeHRM-a u produkciono okruženje.

## 7. Konačni rezultati

### Lokalno izvršavanje

- Ukupno testova: 115
- Passed: 115
- Failed: 0
- Skipped: 0
- Trajanje: približno 13 minuta i 32 sekunde
- Rezultat: PASS

### GitHub Actions izvršavanje

- Ukupno testova: 115
- Passed: 115
- Failed: 0
- Skipped: 0
- Status workflow-a: Success
- Ukupno trajanje workflow-a: približno 16 minuta
- Rezultat: PASS

## 8. Problemi otkriveni tokom stabilizacije

Tokom izvršavanja u čistom CI okruženju otkriveni su problemi koji se
nisu pojavljivali nad dugotrajnom lokalnom bazom:

- nedostajali su unapred pripremljeni Time i Leave podaci;
- testovi izveštaja zavisili su od odobrenog timesheet-a;
- jedan API test koristio je fiksni interni identifikator zaposlenog;
- pojedine kratkotrajne toast poruke nisu bile pouzdane u CI okruženju;
- određene stranice zahtevale su čekanje da se navigacija potpuno učita;
- Playwright Chromium morao je posebno da se instalira na CI računaru.

Problemi su rešeni dinamičkim pronalaženjem podataka, stabilnijim
čekanjima, proverom stvarnog stanja aplikacije i proširenjem
provisioning skripte.

## 9. Procena kvaliteta

Kritični poslovni tokovi obuhvaćeni automatizovanim testovima uspešno
prolaze u lokalnom i izolovanom CI okruženju. Testovi se izvršavaju nad
čistom instalacijom sa automatski pripremljenim sintetičkim podacima.

U trenutnom obuhvatu nisu ostali otvoreni kritični automatizovani
testovi. Rezultat 115/115 potvrđuje stabilnost pokrivenih funkcionalnosti,
ali ne predstavlja dokaz da aplikacija nema greške van definisanog
opsega testiranja.

## 10. Zaključak

Planirani QA proces je uspešno realizovan. Projekat sadrži test plan,
ručne test slučajeve, UI i API automatizaciju, ponovljivu pripremu test
podataka, CI pipeline, rezultate izvršavanja i vizuelne dokaze.

Konačni rezultat automatizovanog regresionog testiranja je PASS.