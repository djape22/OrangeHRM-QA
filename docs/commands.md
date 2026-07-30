## Git komande

#Pravljenje lokalnog Git repozitorijuma:

```powershell
   git init

#Prikaz promena:

   git status --short

#Priprema fajlova za čuvanje:

   git add naziv-fajla

#Čuvanje pripremljene verzije projekta:

   git commit -m "opis promene"

#Provera da li Git ignoriše .env:

   git check-ignore -v .env

### Pokretanje testnog okruženja
   docker compose up -d
   docker compose ps

# Otvaranje aplikacije
   Start-Process http://localhost:8080

# Zaustavljanje bez brisanja podataka
   docker compose stop

## Provera .NET okruženja

   dotnet --version  

## Inicijalno kreiranje C# test projekta — pokreće se samo jednom

   cd automation
   dotnet new nunit -n OrangeHRM.Automation -f net10.0

## Instalacija Playwright paketa — samo jednom

   cd C:\Users\predr\OrangeHRM-QA\automation\OrangeHRM.Automation
   dotnet add package Microsoft.Playwright.NUnit
   dotnet build

## Instalacija Chromium browsera — prvi put i posle ažuriranja Playwrighta

   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\bin\Debug\net10.0\playwright.ps1 install chromium

## Pokretanje automatizovanih testova

   dotnet build
   dotnet test

## Provera fajlova pre Git commita

Ove komande samo prikazuju stanje i pomažu da proverimo da među fajlovima nema `.env`, lozinki ili nepotrebnih rezultata.

```powershell
git status --short
git status --short --untracked-files=all
```

## Priprema fajlova za Git commit

```powershell
git add .env.example docs automation evidence
git status --short
git diff --cached --stat
```

## Čuvanje promena u Git istoriji

```powershell
git commit -m "kratak opis promene"
git status --short
```
## Povezivanje lokalnog projekta sa GitHub repozitorijumom

Ove komande se koriste samo prilikom prvog povezivanja:

```powershell
git remote add origin https://github.com/djape22/OrangeHRM-QA.git
git remote -v
git push -u origin main
```

Za svako naredno slanje dovoljno je:

```powershell
git push
```

## DotNetEnv i pokretanje C# testova

Jednokratno dodavanje biblioteke za učitavanje lokalnog `.env` fajla:

```powershell
cd C:\Users\predr\OrangeHRM-QA\automation\OrangeHRM.Automation
dotnet package add DotNetEnv
dotnet build
```

Pokretanje svih automatizovanih testova iz terminala:

```powershell
dotnet test
```