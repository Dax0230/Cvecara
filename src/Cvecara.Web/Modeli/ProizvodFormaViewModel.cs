using System.ComponentModel.DataAnnotations;
using Cvecara.DAL.Entiteti;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cvecara.Web.Modeli
{
    /// <summary>Forma za unos i izmenu proizvoda (cvet ili buket) u admin panelu.</summary>
    public class ProizvodFormaViewModel
    {
        public int Id { get; set; }

        /// <summary>"Cvet" ili "Buket"; od njega zavisi koja se polja prikazuju.</summary>
        public string Tip { get; set; } = string.Empty;

        [Required(ErrorMessage = "Naziv je obavezan.")]
        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        [Range(1, 1_000_000, ErrorMessage = "Cena mora biti veća od 0.")]
        [Display(Name = "Cena (RSD)")]
        public decimal Cena { get; set; }

        [Range(0, 100_000, ErrorMessage = "Zaliha ne može biti negativna.")]
        [Display(Name = "Zaliha (kom)")]
        public int Zaliha { get; set; }

        [Display(Name = "Putanja slike (npr. /images/products/ruza-crvena.jpg)")]
        public string? Slika { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Izaberite kategoriju.")]
        [Display(Name = "Kategorija")]
        public int KategorijaId { get; set; }

        public string? Boja { get; set; }

        [Display(Name = "Broj cvetova")]
        public int BrojCvetova { get; set; }

        /// <summary>Stavke padajuće liste; popunjava kontroler.</summary>
        public List<SelectListItem> Kategorije { get; set; } = new();

        // Prazan konstruktor koristi ASP.NET kada prima podatke iz forme
        public ProizvodFormaViewModel() { }

        public ProizvodFormaViewModel(Proizvod proizvod)
        {
            Id = proizvod.Id;
            Tip = proizvod.Tip;
            Naziv = proizvod.Naziv;
            Opis = proizvod.Opis;
            Cena = proizvod.Cena;
            Zaliha = proizvod.Zaliha;
            Slika = proizvod.Slika;
            KategorijaId = proizvod.KategorijaId;
            if (proizvod is Cvet cvet) Boja = cvet.Boja;
            if (proizvod is Buket buket) BrojCvetova = buket.BrojCvetova;
        }

        public Proizvod UEntitet()
        {
            Proizvod proizvod = Tip == "Buket"
                ? new Buket { BrojCvetova = BrojCvetova }
                : new Cvet { Boja = Boja };

            proizvod.Id = Id;
            proizvod.Naziv = Naziv;
            proizvod.Opis = Opis;
            proizvod.Cena = Cena;
            proizvod.Zaliha = Zaliha;
            proizvod.Slika = Slika;
            proizvod.KategorijaId = KategorijaId;
            return proizvod;
        }
    }
}
