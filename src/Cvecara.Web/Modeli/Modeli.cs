using System.ComponentModel.DataAnnotations;

namespace Cvecara.Web.Modeli
{
    // Modeli za forme. Atributi daju natpise i poruke o greškama.

    public class PrijavaModel
    {
        [Required(ErrorMessage = "Unesite e-mail.")]
        [EmailAddress(ErrorMessage = "Neispravan e-mail.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite lozinku.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;
    }

    public class RegistracijaModel
    {
        [Required(ErrorMessage = "Unesite ime i prezime.")]
        [Display(Name = "Ime i prezime")]
        public string ImePrezime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite e-mail.")]
        [EmailAddress(ErrorMessage = "Neispravan e-mail.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite lozinku.")]
        [MinLength(6, ErrorMessage = "Lozinka mora imati bar 6 karaktera.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; } = string.Empty;
    }

    public class PorucivanjeModel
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
    }
}
