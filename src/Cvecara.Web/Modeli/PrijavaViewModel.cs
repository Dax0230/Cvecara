using System.ComponentModel.DataAnnotations;

namespace Cvecara.Web.Modeli
{
    /// <summary>Forma za prijavu.</summary>
    public class PrijavaViewModel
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
}
