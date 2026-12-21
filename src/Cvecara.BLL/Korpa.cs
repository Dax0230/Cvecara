using Cvecara.DAL.Entiteti;

namespace Cvecara.BLL
{
    /// <summary>Stavka u korpi.</summary>
    public class StavkaKorpe
    {
        public int ProizvodId { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string? Slika { get; set; }
        public decimal Cena { get; set; }
        public int Kolicina { get; set; }

        public decimal Iznos => Cena * Kolicina;
    }

    /// <summary>
    /// Korpa kupca. Čuva se u sesiji (ne u bazi), a u bazu ide tek kao porudžbina.
    /// </summary>
    public class Korpa
    {
        public List<StavkaKorpe> Stavke { get; set; } = new();

        public decimal Ukupno => Stavke.Sum(s => s.Iznos);
        public int BrojArtikala => Stavke.Sum(s => s.Kolicina);
        public bool JePrazna => Stavke.Count == 0;

        public void Dodaj(Proizvod proizvod, int kolicina)
        {
            var stavka = Stavke.FirstOrDefault(s => s.ProizvodId == proizvod.Id);
            if (stavka == null)
            {
                stavka = new StavkaKorpe { ProizvodId = proizvod.Id, Naziv = proizvod.Naziv, Slika = proizvod.Slika, Cena = proizvod.Cena };
                Stavke.Add(stavka);
            }
            stavka.Kolicina += kolicina;
        }

        public void Ukloni(int proizvodId) => Stavke.RemoveAll(s => s.ProizvodId == proizvodId);
    }
}
