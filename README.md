# Cvećara

Jednostavna web aplikacija za online prodaju cveća. Timski projekat iz predmeta **Razvoj softvera otvorenog koda**, objavljen pod [MIT licencom](LICENSE).

## Šta aplikacija radi

**Kupac**
- pregled cveća i buketa, pretraga po nazivu i filter po kategoriji, detalji proizvoda
- registracija, prijava i odjava
- korpa (dodavanje, uklanjanje, provera zalihe)
- poručivanje: adresa, telefon, datum isporuke i tekst čestitke; zaliha se automatski umanjuje
- pregled svojih porudžbina i njihovog statusa

**Administrator** (`/Admin`)
- pregled: broj proizvoda, porudžbina, ukupan promet i proizvodi sa malom zalihom (manje od 5)
- dodavanje, izmena i brisanje proizvoda (cvet ili buket) i kategorija
- promena statusa porudžbine: Nova → U pripremi → Isporučena, ili Otkazana

**Kontakt** (`/Pocetna/Kontakt`): telefon, e-mail, adresa, radno vreme, Instagram i mapa. Podaci su na jednom mestu, u `src/Cvecara.Web/Pomocne/PodaciCvecare.cs`, i odatle se prikazuju i u podnožju svake stranice.

Početni administrator: **admin@cvecara.rs** / **admin123**

## Tehnologije

C#, ASP.NET Core MVC (.NET 9), Razor, Bootstrap 5, Entity Framework Core 9, SQL Server (SSMS).

Svi nazivi u kodu (klase, svojstva, metode, promenljive, tabele i adrese stranica) su na srpskom. Na engleskom su ostali samo delovi koje traži sam ASP.NET (npr. sufiks `Controller`, akcija `Index`, folderi `Views` i `wwwroot`).

Namerno je jednostavno: prijava je preko kolačića (cookie) sa ulogama `Admin` i `Kupac`, korpa se čuva u sesiji, a lozinke se čuvaju kao običan tekst. To je dovoljno za školski projekat, ali u pravoj aplikaciji lozinka bi se heširala (npr. ASP.NET Core Identity).

## Troslojna arhitektura

Rešenje `src/Cvecara.slnx` ima tri projekta. Zavisnosti idu samo nadole: **Web → BLL → DAL**.

```
src/
├── Cvecara.Web/            Prezentacioni sloj (ono što korisnik vidi)
│   ├── Kontroleri/         Pocetna, Proizvodi, Korpa, Porudzbine, Nalog, Admin
│   ├── Modeli/             ViewModel-i: jedino njih koriste Razor stranice
│   ├── Pomocne/            Prikaz (cena, datum, status), KorpaUSesiji, PodaciCvecare (kontakt)
│   ├── Views/              Razor stranice
│   └── Program.cs          Početna tačka: baza, servisi, prijava, sesija
├── Cvecara.BLL/            Poslovna logika
│   ├── Servisi/            ProizvodServis, KategorijaServis, PorudzbinaServis, KorisnikServis
│   └── Korpa.cs            Korpa i StavkaKorpe
└── Cvecara.DAL/            Pristup podacima
    ├── Entiteti/           Kategorija, Proizvod → Cvet, Buket, Korisnik, Porudzbina, StavkaPorudzbine
    └── CvecaraKontekst.cs  Veza sa bazom
```

- **DAL** opisuje podatke: entiteti su redovi tabela, a `CvecaraKontekst` (Entity Framework) ih čita iz baze i upisuje u nju.
- **BLL** koristi `CvecaraKontekst` i sadrži pravila: npr. ne može se poručiti više nego što ima na zalihi, datum isporuke ne sme biti u prošlosti, kategorija sa proizvodima se ne može obrisati.
- **Web** poziva samo servise iz BLL-a. Kontroleri nikad ne rade direktno sa bazom; samo `Program.cs` pri pokretanju prosleđuje connection string.
- **ViewModel-i** (`Cvecara.Web/Modeli`): Razor stranice ne koriste entitete iz DAL-a. Kontroler dobije entitet od servisa, napravi od njega ViewModel (npr. `new PorudzbinaViewModel(porudzbina)`) i njega prosledi stranici. Forme se primaju takođe kao ViewModel, pa se metodom `UEntitet()` pretvaraju u entitet za čuvanje. Natpisi polja i pravila provere su zato u ViewModel-ima, a ne u entitetima.

## OOP u projektu

- **Nasleđivanje:** apstraktna klasa `Proizvod` → `Cvet` (ima boju) i `Buket` (ima broj cvetova). U bazi su u jednoj tabeli `Proizvodi` sa kolonom `TipProizvoda`.
- **Apstrakcija i polimorfizam:** apstraktno svojstvo `Proizvod.Tip` vraća „Cvet“ ili „Buket“ u zavisnosti od stvarnog tipa.
- **Enkapsulacija:** pravila su u metodama klasa: `Proizvod.SmanjiZalihu()`, `Proizvod.MalaZaliha`, `Porudzbina.IzracunajUkupno()`, `Korpa.Dodaj()/Ukloni()/Ukupno`.
- **Dependency injection:** servisi dobijaju `CvecaraKontekst`, a kontroleri servise, kroz konstruktor.

## Baza (tabele)

`Kategorije`, `Proizvodi` (cveće i buketi), `Korisnici`, `Porudzbine`, `StavkePorudzbine`. Veze: kategorija ima više proizvoda, korisnik ima više porudžbina, porudžbina ima više stavki, stavka pokazuje na proizvod.

## Pokretanje

Potrebno: Visual Studio 2022 (17.13+), .NET 9 SDK, SQL Server (može LocalDB koji dolazi uz Visual Studio) i SSMS.

1. **Baza:** u SSMS-u se povezati na server `(localdb)\MSSQLLocalDB`, otvoriti `database/Cvecara.sql` i pritisnuti **Execute** (F5). Pravi bazu `Cvecara`, tabele i početne podatke.
2. **Connection string** je u `src/Cvecara.Web/appsettings.json`:
   ```json
   "CvecaraDb": "Server=(localdb)\\MSSQLLocalDB;Database=Cvecara;Trusted_Connection=True;TrustServerCertificate=True"
   ```
   Ako koristite drugi server, `Server=` treba da bude isto ime kao u SSMS prozoru *Connect to Server* (npr. `.\SQLEXPRESS`).
3. Otvoriti `src/Cvecara.slnx`, postaviti **Cvecara.Web** kao startup projekat i pokrenuti (F5).

Korak 1 je obavezan: aplikacija ne pravi bazu sama. Bez njega javlja grešku „Cannot open database "Cvecara"“. Ako baza već postoji, skripta u njoj ne menja ništa.

Korisne SQL komande u SSMS-u:
```sql
USE Cvecara;
SELECT * FROM Korisnici;
SELECT * FROM Porudzbine;
```

## Kad se promeni neki entitet

Isto polje treba dodati u klasu u `Cvecara.DAL/Entiteti` i u tabelu u bazi, a ako se prikazuje ili unosi na stranici, i u odgovarajući ViewModel u `Cvecara.Web/Modeli`. Primer za novo polje `Poreklo` u klasi `Proizvod`:
```sql
ALTER TABLE Proizvodi ADD Poreklo nvarchar(100) NULL;
```
Istu kolonu dodati i u `database/Cvecara.sql`, da bi je dobili i ostali članovi tima.

## Rad u timu (Git)

- `main` je uvek ispravna verzija; za svaki zadatak nova grana `feature/naziv` i Pull Request.
- Svaki član pravi najmanje 3 commit-a sa jasnim porukama.

## Licenca

MIT, videti [LICENSE](LICENSE).
