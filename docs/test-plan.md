# Plan testiranja aplikacije OrangeHRM

**Projekat:** Projektovanje i automatizacija testiranja na primeru aplikacije OrangeHRM  
**Verzija dokumenta:** 0.1  
**Datum:** 26.07.2026.  
**Test inženjer:** Predrag Gaćeša  

## 1. Cilj

Cilj projekta je procena kvaliteta open-source aplikacije OrangeHRM 5.9 kroz kompletan QA proces koji obuhvata planiranje, manuelno testiranje, prijavljivanje defekata, automatizaciju UI testova, odabrana API testiranja i regresiono testiranje.

## 2. Obim testiranja

### Detaljno testiranje

- autentifikacija i upravljanje sesijom;
- Admin modul i korisničke uloge;
- PIM i upravljanje zaposlenima;
- upravljanje odsustvima;
- evidencija vremena i prisustva;
- zapošljavanje;
- My Info i zaštita podataka zaposlenog.

### Odabrani scenariji

- Performance;
- Claim;
- Maintenance.

### Smoke i regresiono testiranje

- Dashboard;
- Directory;
- Buzz.

## 3. Van obima

Projekat neće obuhvatiti:

- kompletan obračun plata i bonusa jer ne postoje kao potpuni moduli u OrangeHRM Starter 5.9;
- mobilnu aplikaciju;
- potpuno penetraciono testiranje;
- testiranje velikog opterećenja;
- komercijalne OrangeHRM module;
- stvarne podatke zaposlenih i kompanije.

## 4. Pristup testiranju

Biće korišćeni:

- testiranje zasnovano na riziku;
- testiranje crnom kutijom;
- eksploratorno testiranje;
- pozitivni i negativni scenariji;
- particionisanje ekvivalencije;
- analiza graničnih vrednosti;
- tabele odlučivanja;
- testiranje promene stanja;
- provera korisničkih uloga i ovlašćenja;
- end-to-end poslovni scenariji;
- smoke i regresiono testiranje.

## 5. Vrste testiranja

- funkcionalno testiranje;
- testiranje korisničkog interfejsa;
- testiranje odabranih API endpointa;
- integraciono testiranje povezanih modula;
- validacija podataka;
- testiranje autentifikacije i autorizacije;
- osnovne provere upotrebljivosti i pristupačnosti;
- provera rada u Chrome i Edge pregledačima;
- regresiono testiranje.

## 6. Testno okruženje

- OrangeHRM Starter 5.9;
- MariaDB 10.11;
- Docker Desktop i Docker Compose;
- Windows 11;
- Microsoft Edge i Google Chrome;
- lokalna adresa: http://localhost:8080;
- isključivo sintetički testni podaci.

## 7. Automatizacija

Za automatizaciju će biti korišćeni:

- C#;
- .NET;
- Playwright for .NET;
- NUnit;
- Page Object Model;
- parametrizovani testovi;
- GitHub Actions.

Prioritet za automatizaciju imaju kritični smoke i regresioni scenariji.

## 8. Ulazni kriterijumi (Entry Criteria)

Testiranje može da počne kada:

- lokalno testno okruženje radi;
- kontejneri aplikacije i baze imaju ispravan status;
- administratorska prijava funkcioniše;
- postoje početna rezervna kopija baze i ključ za enkripciju;
- definisani su obim, funkcionalnosti i rizici.

## 9. Izlazni kriterijumi (Exit Criteria)

Testiranje je završeno kada:

- budu izvršeni svi kritični i testovi visokog prioriteta;
- nema otvorenih kritičnih defekata;
- ozbiljni defekti budu rešeni ili formalno prihvaćeni;
- automatizovani smoke i regresioni testovi prolaze;
- rezultati i defekti budu dokumentovani;
- bude pripremljen završni izveštaj o kvalitetu.

## 10. Rezultati projekta

- plan testiranja;
- inventar funkcionalnosti i rizika;
- test scenariji i test slučajevi;
- testni podaci;
- matrica sledljivosti;
- izveštaji o defektima sa dokazima;
- C# projekat automatizovanih testova;
- izveštaji automatizovanog izvršavanja;
- GitHub Actions proces;
- završni izveštaj;
- dokumentacija i prezentacija diplomskog rada.

## 11. Metrike

Pratiće se:

- broj planiranih i izvršenih testova;
- broj uspešnih, neuspešnih i blokiranih testova;
- pokrivenost modula i zahteva;
- broj defekata prema ozbiljnosti i modulu;
- stanje rešavanja defekata;
- broj automatizovanih testova;
- uspešnost regresionog testiranja.

## 12. Plan rada

- 1–2. nedelja: okruženje, obim, zahtevi i rizici;
- 3–5. nedelja: manuelno funkcionalno i eksploratorno testiranje;
- 6–9. nedelja: C# automatizacija UI testova;
- 10. nedelja: odabrano API, autorizaciono i kompatibilno testiranje;
- 11. nedelja: regresija i ponovno testiranje defekata;
- 12. nedelja: završni izveštaj, dokumentacija i priprema odbrane.

## 13. Glavni rizici

- preveliki obim za jednog testera;
- destruktivne operacije u Maintenance modulu;
- zavisnost testnih podataka između modula;
- promena stanja aplikacije koja utiče na ponovljivost;
- nedostupni ili nedokumentovani API endpointi;
- slučajno izlaganje pristupnih ili HR podataka.

Destruktivni testovi izvršavaće se samo lokalno i nakon izrade odgovarajuće rezervne kopije.