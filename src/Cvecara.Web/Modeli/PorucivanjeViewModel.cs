using System.ComponentModel.DataAnnotations;

namespace Cvecara.Web.Modeli
{
    /// <summary>Forma za poručivanje, sa pregledom korpe iznad nje.</summary>
    public class PorucivanjeViewModel
    {
        [Required(ErrorMessage = "Unesite adresu.")]
        [Display(Name = "Adresa za dostavu")]
        public string Adresa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite telefon.")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Izaberite datum isporuke.")]
        [DataType(DataType.Date)]
        [Display(Name = "Datum isporuke")]
        public DateTime DatumIsporuke { get; set; } = DateTime.Today.AddDays(1);

        [StringLength(300)]
        [Display(Name = "Tekst čestitke (opciono)")]
        public string? TekstCestitke { get; set; }

        // Samo za prikaz; popunjava kontroler iz korpe
        public decimal Ukupno { get; set; }
        public int BrojArtikala { get; set; }
    }
}
