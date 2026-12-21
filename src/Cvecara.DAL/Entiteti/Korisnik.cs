namespace Cvecara.DAL.Entiteti
{
    /// <summary>Korisnik aplikacije. Uloga je "Admin" ili "Kupac".</summary>
    public class Korisnik
    {
        public const string UlogaAdmin = "Admin";
        public const string UlogaKupac = "Kupac";

        public int Id { get; set; }
        public string ImePrezime { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
        public string Uloga { get; set; } = UlogaKupac;

        public List<Porudzbina> Porudzbine { get; set; } = new();
    }
}
