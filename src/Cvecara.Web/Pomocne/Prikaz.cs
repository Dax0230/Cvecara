using System.Globalization;
using System.Security.Claims;
using Cvecara.DAL.Entiteti;

namespace Cvecara.Web.Pomocne
{
    /// <summary>Pomoćne metode za prikaz cena, datuma i statusa na srpskom.</summary>
    public static class Prikaz
    {
        private static readonly CultureInfo Srpski = CultureInfo.GetCultureInfo("sr-Latn-RS");

        public static string Cena(decimal iznos) => iznos.ToString("N2", Srpski) + " RSD";

        public static string Datum(DateTime datum) => datum.ToString("dd.MM.yyyy.");

        public static string Slika(string? putanja) => string.IsNullOrEmpty(putanja) ? "/images/logo.png" : putanja;

        public static string Status(StatusPorudzbine status) => status switch
        {
            StatusPorudzbine.Nova => "Nova",
            StatusPorudzbine.UPripremi => "U pripremi",
            StatusPorudzbine.Isporucena => "Isporučena",
            StatusPorudzbine.Otkazana => "Otkazana",
            _ => status.ToString()
        };

        /// <summary>Bootstrap klasa za boju oznake statusa.</summary>
        public static string StatusBoja(StatusPorudzbine status) => status switch
        {
            StatusPorudzbine.Nova => "bg-warning text-dark",
            StatusPorudzbine.UPripremi => "bg-info text-dark",
            StatusPorudzbine.Isporucena => "bg-success",
            _ => "bg-secondary"
        };

        /// <summary>Da li u meniju treba prikazati admin panel.</summary>
        public static bool JeAdmin(this ClaimsPrincipal korisnik) => korisnik.IsInRole(Korisnik.UlogaAdmin);
    }
}
