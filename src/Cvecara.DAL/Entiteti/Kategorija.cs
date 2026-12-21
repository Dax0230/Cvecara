using System.ComponentModel.DataAnnotations;

namespace Cvecara.DAL.Entiteti
{
    /// <summary>Kategorija proizvoda (npr. Ruže, Sobno cveće, Buketi).</summary>
    public class Kategorija
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Opis { get; set; }

        public List<Proizvod> Proizvodi { get; set; } = new();
    }
}
