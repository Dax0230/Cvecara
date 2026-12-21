-- Baza za Cvećaru. Otvori u SSMS (server (localdb)\MSSQLLocalDB) i pritisni Execute (F5).
-- Pravi bazu Cvecara, tabele i početne podatke (admin: admin@cvecara.rs / admin123).
-- Ako baza već postoji, skripta ne menja ništa u njoj.

IF DB_ID(N'Cvecara') IS NULL CREATE DATABASE Cvecara;
GO
USE Cvecara;
GO

IF OBJECT_ID(N'Kategorije') IS NULL
BEGIN
    -- ===== Tabele =====

    CREATE TABLE Kategorije (
        Id int IDENTITY PRIMARY KEY,
        Naziv nvarchar(100) NOT NULL,
        Opis nvarchar(500) NULL
    );

    CREATE TABLE Korisnici (
        Id int IDENTITY PRIMARY KEY,
        ImePrezime nvarchar(max) NOT NULL,
        Email nvarchar(450) NOT NULL UNIQUE,
        Lozinka nvarchar(max) NOT NULL,
        Uloga nvarchar(max) NOT NULL              -- 'Admin' ili 'Kupac'
    );

    CREATE TABLE Proizvodi (
        Id int IDENTITY PRIMARY KEY,
        Naziv nvarchar(max) NOT NULL,
        Opis nvarchar(max) NULL,
        Cena decimal(10,2) NOT NULL,
        Zaliha int NOT NULL,
        Slika nvarchar(max) NULL,
        KategorijaId int NOT NULL REFERENCES Kategorije(Id),
        TipProizvoda nvarchar(8) NOT NULL,        -- 'Cvet' ili 'Buket'
        BrojCvetova int NULL,                     -- samo za buket
        Boja nvarchar(max) NULL                   -- samo za cvet
    );

    CREATE TABLE Porudzbine (
        Id int IDENTITY PRIMARY KEY,
        DatumKreiranja datetime2 NOT NULL,
        Adresa nvarchar(max) NOT NULL,
        Telefon nvarchar(max) NOT NULL,
        DatumIsporuke datetime2 NOT NULL,
        TekstCestitke nvarchar(max) NULL,
        Status nvarchar(max) NOT NULL,            -- 'Nova', 'UPripremi', 'Isporucena', 'Otkazana'
        Ukupno decimal(10,2) NOT NULL,
        KorisnikId int NOT NULL REFERENCES Korisnici(Id) ON DELETE CASCADE
    );

    CREATE TABLE StavkePorudzbine (
        Id int IDENTITY PRIMARY KEY,
        Kolicina int NOT NULL,
        Cena decimal(10,2) NOT NULL,
        PorudzbinaId int NOT NULL REFERENCES Porudzbine(Id) ON DELETE CASCADE,
        ProizvodId int NOT NULL REFERENCES Proizvodi(Id)
    );

    -- ===== Početni podaci =====

    INSERT INTO Korisnici (ImePrezime, Email, Lozinka, Uloga) VALUES
    (N'Administrator', N'admin@cvecara.rs', N'admin123', N'Admin');

    -- Kategorije dobijaju Id 1, 2, 3 i 4, i na njih se pozivaju proizvodi ispod
    INSERT INTO Kategorije (Naziv, Opis) VALUES
    (N'Ruže', N'Rezane ruže u više boja.'),
    (N'Tulipani', N'Sezonski tulipani.'),
    (N'Sobno cveće', N'Cveće u saksiji.'),
    (N'Buketi', N'Gotovi buketi za svaku priliku.');

    INSERT INTO Proizvodi (TipProizvoda, KategorijaId, Naziv, Opis, Cena, Zaliha, Boja, Slika) VALUES
    (N'Cvet', 1, N'Crvena ruža', N'Klasična crvena ruža.', 250, 100, N'Crvena', N'/images/products/ruza-crvena.svg'),
    (N'Cvet', 1, N'Bela ruža', N'Elegantna bela ruža.', 250, 80, N'Bela', N'/images/products/ruza-bela.svg'),
    (N'Cvet', 1, N'Roze ruža', N'Nežna roze ruža.', 230, 4, N'Roze', N'/images/products/ruza-roze.svg'),
    (N'Cvet', 2, N'Žuti tulipan', N'Tulipan jarke žute boje.', 150, 60, N'Žuta', N'/images/products/tulipan-zuti.svg'),
    (N'Cvet', 2, N'Ljubičasti tulipan', N'Tulipan ljubičaste boje.', 160, 45, N'Ljubičasta', N'/images/products/tulipan-ljubicasti.svg'),
    (N'Cvet', 3, N'Orhideja', N'Bela orhideja u saksiji.', 2400, 12, N'Bela', N'/images/products/orhideja.svg'),
    (N'Cvet', 3, N'Fikus', N'Zelena sobna biljka.', 1800, 3, N'Zelena', N'/images/products/fikus.svg');

    INSERT INTO Proizvodi (TipProizvoda, KategorijaId, Naziv, Opis, Cena, Zaliha, BrojCvetova, Slika) VALUES
    (N'Buket', 4, N'Buket 15 crvenih ruža', N'Buket od 15 crvenih ruža.', 4200, 10, 15, N'/images/products/buket-ruze.svg'),
    (N'Buket', 4, N'Prolećni buket', N'Mešani buket tulipana i frezija.', 3100, 8, 21, N'/images/products/buket-prolecni.svg'),
    (N'Buket', 4, N'Venčani buket', N'Buket za mladu od belih ruža.', 6500, 2, 25, N'/images/products/buket-vencani.svg');

END
GO
