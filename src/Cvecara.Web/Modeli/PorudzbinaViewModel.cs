using Cvecara.DAL.Entiteti;
using Cvecara.Web.Pomocne;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cvecara.Web.Modeli
{
    /// <summary>Porudžbina za prikaz: u listi i na stranici sa detaljima.</summary>
    public class PorudzbinaViewModel
    {
        public int Id { get; }
        public string? Kupac { get; }
        public string? KupacEmail { get; }
        public DateTime DatumKreiranja { get; }
        public DateTime DatumIsporuke { get; }
        public string Adresa { get; }
        public string Telefon { get; }
        public string? TekstCestitke { get; }
        public string Status { get; }
        public string StatusBoja { get; }
        public decimal Ukupno { get; }
        public List<StavkaPorudzbineViewModel> Stavke { get; }

        /// <summary>Svi statusi za padajuću listu u admin panelu; trenutni je izabran.</summary>
        public List<SelectListItem> Statusi { get; }

        public PorudzbinaViewModel(Porudzbina porudzbina)
        {
            Id = porudzbina.Id;
            Kupac = porudzbina.Korisnik?.ImePrezime;
            KupacEmail = porudzbina.Korisnik?.Email;
            DatumKreiranja = porudzbina.DatumKreiranja;
            DatumIsporuke = porudzbina.DatumIsporuke;
            Adresa = porudzbina.Adresa;
            Telefon = porudzbina.Telefon;
            TekstCestitke = porudzbina.TekstCestitke;
            Status = Prikaz.Status(porudzbina.Status);
            StatusBoja = Prikaz.StatusBoja(porudzbina.Status);
            Ukupno = porudzbina.Ukupno;
            Stavke = porudzbina.Stavke.Select(s => new StavkaPorudzbineViewModel(s)).ToList();
            Statusi = Enum.GetValues<StatusPorudzbine>()
                .Select(s => new SelectListItem(Prikaz.Status(s), s.ToString(), s == porudzbina.Status))
                .ToList();
        }
    }

    public class StavkaPorudzbineViewModel
    {
        public string? Proizvod { get; }
        public decimal Cena { get; }
        public int Kolicina { get; }
        public decimal Iznos => Cena * Kolicina;

        public StavkaPorudzbineViewModel(StavkaPorudzbine stavka)
        {
            Proizvod = stavka.Proizvod?.Naziv;
            Cena = stavka.Cena;
            Kolicina = stavka.Kolicina;
        }
    }
}
