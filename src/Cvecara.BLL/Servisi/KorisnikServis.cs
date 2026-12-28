using Cvecara.DAL;
using Cvecara.DAL.Entiteti;

namespace Cvecara.BLL.Servisi
{
    public class KorisnikServis
    {
        private readonly CvecaraKontekst _baza;

        public KorisnikServis(CvecaraKontekst baza)
        {
            _baza = baza;
        }

        /// <summary>Vraća korisnika ako su e-mail i lozinka ispravni, inače null.</summary>
        public Korisnik? Prijava(string email, string lozinka)
        {
            var korisnik = _baza.Korisnici.FirstOrDefault(k => k.Email == email.Trim());
            return korisnik?.Lozinka == lozinka ? korisnik : null;
        }

        /// <summary>Vraća poruku o grešci ili null ako je registracija uspela.</summary>
        public string? Registracija(string imePrezime, string email, string lozinka)
        {
            if (_baza.Korisnici.Any(k => k.Email == email.Trim()))
                return "Korisnik sa ovom e-mail adresom već postoji.";

            _baza.Add(new Korisnik
            {
                ImePrezime = imePrezime.Trim(),
                Email = email.Trim(),
                Lozinka = lozinka,
                Uloga = Korisnik.UlogaKupac
            });
            _baza.SaveChanges();
            return null;
        }
    }
}
