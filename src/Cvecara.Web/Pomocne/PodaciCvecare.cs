namespace Cvecara.Web.Pomocne
{
    /// <summary>
    /// Kontakt podaci cvećare. Prikazuju se na stranici Kontakt i u podnožju sajta,
    /// pa je dovoljno promeniti ih samo ovde.
    /// </summary>
    public static class PodaciCvecare
    {
        public const string Naziv = "Cvećara";
        public const string Telefon = "+381 60 123 4567";
        public const string Email = "info@cvecara.rs";
        public const string Adresa = "Gundulićeva 19";
        public const string Grad = "23000 Zrenjanin";
        public const string Instagram = "cvecara.rs";

        public static readonly string[] RadnoVreme =
        {
            "Ponedeljak – petak: 08:00 – 20:00",
            "Subota: 09:00 – 17:00",
            "Nedelja: zatvoreno"
        };
    }
}
