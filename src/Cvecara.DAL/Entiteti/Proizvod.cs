using System.ComponentModel.DataAnnotations;

namespace Cvecara.DAL.Entiteti
{
    /// <summary>
    /// Apstraktna klasa za sve proizvode. Nasleđuju je Cvet i Buket.
    /// </summary>
    public abstract class Proizvod
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        [Range(1, 1_000_000, ErrorMessage = "Cena mora biti veća od 0.")]
        [Display(Name = "Cena (RSD)")]
        public decimal Cena { get; set; }

        [Range(0, 100_000, ErrorMessage = "Zaliha ne može biti negativna.")]
        [Display(Name = "Zaliha (kom)")]
        public int Zaliha { get; set; }

        [Display(Name = "Putanja slike (npr. /images/products/ruza-crvena.svg)")]
        public string? Slika { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Izaberite kategoriju.")]
        [Display(Name = "Kategorija")]
        public int KategorijaId { get; set; }
        public Kategorija? Kategorija { get; set; }

        /// <summary>Naziv tipa za prikaz. Svaka podklasa vraća svoj naziv (polimorfizam).</summary>
        public abstract string Tip { get; }

        public bool MalaZaliha => Zaliha < 5;

        /// <summary>Umanjuje zalihu pri porudžbini.</summary>
        public void SmanjiZalihu(int kolicina)
        {
            if (kolicina > Zaliha)
                throw new InvalidOperationException($"Nema dovoljno proizvoda '{Naziv}' na stanju.");
            Zaliha -= kolicina;
        }
    }
}
