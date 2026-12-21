using Cvecara.DAL;
using Cvecara.DAL.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Cvecara.BLL.Servisi
{
    public class ProizvodServis
    {
        private readonly CvecaraKontekst _baza;

        public ProizvodServis(CvecaraKontekst baza)
        {
            _baza = baza;
        }

        public List<Proizvod> VratiSve() => Pretrazi(null, null);

        /// <summary>Pretraga po nazivu i kategoriji. Uslov koji je null se preskače.</summary>
        public List<Proizvod> Pretrazi(string? pojam, int? kategorijaId)
        {
            IQueryable<Proizvod> upit = _baza.Proizvodi.Include(p => p.Kategorija);

            if (!string.IsNullOrWhiteSpace(pojam))
                upit = upit.Where(p => p.Naziv.Contains(pojam));
            if (kategorijaId != null)
                upit = upit.Where(p => p.KategorijaId == kategorijaId);

            return upit.OrderBy(p => p.Naziv).ToList();
        }

        public Proizvod? VratiPoId(int id) =>
            _baza.Proizvodi.Include(p => p.Kategorija).FirstOrDefault(p => p.Id == id);

        /// <summary>Dodaje novi (Id = 0) ili menja postojeći proizvod.</summary>
        public void Sacuvaj(Proizvod proizvod)
        {
            _baza.Update(proizvod);
            _baza.SaveChanges();
        }

        /// <summary>Vraća poruku o grešci ili null ako je brisanje uspelo.</summary>
        public string? Obrisi(int id)
        {
            var proizvod = VratiPoId(id);
            if (proizvod == null)
                return "Proizvod ne postoji.";
            if (_baza.StavkePorudzbine.Any(s => s.ProizvodId == id))
                return "Proizvod postoji u porudžbinama i ne može se obrisati.";

            _baza.Remove(proizvod);
            _baza.SaveChanges();
            return null;
        }
    }
}
