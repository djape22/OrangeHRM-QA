# Evidencija izvršenja automatizovanih testova

## Kompletna regresija – 14.11.2026.

- Aplikacija: OrangeHRM OS 5.9
- Lokalno okruženje: Docker Desktop
- CI okruženje: GitHub Actions i Docker Compose
- Browser: Playwright Chromium
- Framework: C#, .NET 10, Playwright i NUnit
- Ukupno testova: 115
- Passed: 115
- Failed: 0
- Skipped: 0
- Rezultat: PASS
- Lokalno trajanje: 13 minuta i 32 sekunde

## Obuhvaćeni moduli

- Authentication
- Admin
- PIM
- Leave
- Time
- Recruitment
- My Info
- Performance
- Dashboard
- Directory
- Maintenance
- Claim
- Buzz
- API

## Test podaci

Pre izvršavanja testova provisioning skripta automatski priprema
potrebne zaposlene, korisničke naloge, organizacionu jedinicu,
projekat, aktivnost, odobren timesheet, Leave podatke i Claim podatke.

Skripta je idempotentna i može se pokrenuti više puta bez pravljenja
duplikata.

## CI rezultat

GitHub Actions pokreće čistu OrangeHRM instalaciju, priprema testne
podatke i izvršava svih 115 testova. Konačno CI izvršavanje završeno je
rezultatom PASS bez neuspešnih i preskočenih testova.

## Zaključak

Kompletna automatizovana regresija uspešno prolazi lokalno i u
izolovanom GitHub Actions okruženju.