using Cvecara.DAL;
using Cvecara.DAL.Entiteti;

namespace Cvecara.BLL.Servisi
{
    public class KategorijaServis
    {
        private readonly CvecaraKontekst _baza;

        public KategorijaServis(CvecaraKontekst baza)
        {
            _baza = baza;
        }

        public List<Kategorija> VratiSve() => _baza.Kategorije.OrderBy(k => k.Naziv).ToList();

        public Kategorija? VratiPoId(int id) => _baza.Kategorije.Find(id);

        /// <summary>Dodaje novu (Id = 0) ili menja postojeću kategoriju.</summary>
        public void Sacuvaj(Kategorija kategorija)
        {
            _baza.Update(kategorija);
            _baza.SaveChanges();
        }

        /// <summary>Vraća poruku o grešci ili null ako je brisanje uspelo.</summary>
        public string? Obrisi(int id)
        {
            var kategorija = VratiPoId(id);
            if (kategorija == null)
                return "Kategorija ne postoji.";
            if (_baza.Proizvodi.Any(p => p.KategorijaId == id))
                return "Kategorija ima proizvode i ne može se obrisati.";

            _baza.Remove(kategorija);
            _baza.SaveChanges();
            return null;
        }
    }
}
