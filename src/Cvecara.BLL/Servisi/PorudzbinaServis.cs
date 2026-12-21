using Cvecara.DAL;
using Cvecara.DAL.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Cvecara.BLL.Servisi
{
    public class PorudzbinaServis
    {
        private readonly CvecaraKontekst _baza;

        public PorudzbinaServis(CvecaraKontekst baza)
        {
            _baza = baza;
        }

        /// <summary>Upisuje porudžbinu sa stavkama iz korpe i smanjuje zalihe. Vraća poruku o grešci ili null.</summary>
        public string? NapraviPorudzbinu(Porudzbina porudzbina, Korpa korpa)
        {
            if (korpa.JePrazna)
                return "Korpa je prazna.";
            if (porudzbina.DatumIsporuke.Date < DateTime.Today)
                return "Datum isporuke ne može biti u prošlosti.";

            foreach (var stavka in korpa.Stavke)
            {
                var proizvod = _baza.Proizvodi.Find(stavka.ProizvodId);
                if (proizvod == null)
                    return $"Proizvod '{stavka.Naziv}' više ne postoji.";
                if (proizvod.Zaliha < stavka.Kolicina)
                    return $"Za proizvod '{proizvod.Naziv}' na stanju je samo {proizvod.Zaliha} kom.";

                proizvod.SmanjiZalihu(stavka.Kolicina);
                porudzbina.Stavke.Add(new StavkaPorudzbine { ProizvodId = proizvod.Id, Kolicina = stavka.Kolicina, Cena = proizvod.Cena });
            }

            porudzbina.IzracunajUkupno();
            _baza.Add(porudzbina);
            _baza.SaveChanges();
            return null;
        }

        public List<Porudzbina> VratiSve() =>
            _baza.Porudzbine.Include(p => p.Korisnik).OrderByDescending(p => p.DatumKreiranja).ToList();

        public List<Porudzbina> VratiPoKorisniku(int korisnikId) =>
            _baza.Porudzbine.Where(p => p.KorisnikId == korisnikId).OrderByDescending(p => p.DatumKreiranja).ToList();

        public Porudzbina? VratiPoId(int id) =>
            _baza.Porudzbine
                .Include(p => p.Korisnik)
                .Include(p => p.Stavke).ThenInclude(s => s.Proizvod)
                .FirstOrDefault(p => p.Id == id);

        public void PromeniStatus(int id, StatusPorudzbine status)
        {
            var porudzbina = _baza.Porudzbine.Find(id);
            if (porudzbina == null) return;

            porudzbina.Status = status;
            _baza.SaveChanges();
        }
    }
}
