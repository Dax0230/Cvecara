using System.ComponentModel.DataAnnotations;

namespace Cvecara.Web.Modeli
{
    /// <summary>Forma za registraciju.</summary>
    public class RegistracijaViewModel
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
}
