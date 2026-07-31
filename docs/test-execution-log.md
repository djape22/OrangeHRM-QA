# Evidencija izvršenja automatizovanih testova

## AUTH regresija – 31.07.2026.

- Aplikacija: OrangeHRM OS 5.9
- Okruženje: lokalni Docker
- Browser: Chromium
- Framework: Playwright, NUnit i C#
- Ukupno testova: 5
- Passed: 5
- Failed: 0
- Rezultat: PASS

### Obuhvaćeni scenariji

- prikaz stranice za prijavu;
- prijava sa ispravnim kredencijalima;
- prijava sa pogrešnom lozinkom;
- prijava sa nepostojećim korisničkim imenom;
- odjava korisnika.

### Napomena

Prvobitni logout test nije pronalazio element pomoću ARIA uloge
Link. Utvrđeno je da je problem bio u lokatoru automatizacije, a ne
u OrangeHRM aplikaciji. Lokator je promenjen tako da koristi logout URL,
nakon čega svih pet testova uspešno prolazi.