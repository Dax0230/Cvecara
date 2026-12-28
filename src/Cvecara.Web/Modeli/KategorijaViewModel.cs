using System.ComponentModel.DataAnnotations;
using Cvecara.DAL.Entiteti;

namespace Cvecara.Web.Modeli
{
    /// <summary>Kategorija za prikaz u tabeli i za formu u admin panelu.</summary>
    public class KategorijaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Opis { get; set; }

        // Prazan konstruktor koristi ASP.NET kada prima podatke iz forme
        public KategorijaViewModel() { }

        public KategorijaViewModel(Kategorija kategorija)
        {
            Id = kategorija.Id;
            Naziv = kategorija.Naziv;
            Opis = kategorija.Opis;
        }

        public Kategorija UEntitet() => new() { Id = Id, Naziv = Naziv, Opis = Opis };
    }
}
