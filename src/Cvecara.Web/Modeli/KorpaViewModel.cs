using Cvecara.BLL;

namespace Cvecara.Web.Modeli
{
    /// <summary>Korpa za prikaz na stranici.</summary>
    public class KorpaViewModel
    {
        public List<StavkaKorpeViewModel> Stavke { get; }
        public decimal Ukupno { get; }

        public KorpaViewModel(Korpa korpa)
        {
            Stavke = korpa.Stavke.Select(s => new StavkaKorpeViewModel(s)).ToList();
            Ukupno = korpa.Ukupno;
        }
    }

    public class StavkaKorpeViewModel
    {
        public int ProizvodId { get; }
        public string Naziv { get; }
        public string? Slika { get; }
        public decimal Cena { get; }
        public int Kolicina { get; }
        public decimal Iznos { get; }

        public StavkaKorpeViewModel(StavkaKorpe stavka)
        {
            ProizvodId = stavka.ProizvodId;
            Naziv = stavka.Naziv;
            Slika = stavka.Slika;
            Cena = stavka.Cena;
            Kolicina = stavka.Kolicina;
            Iznos = stavka.Iznos;
        }
    }
}
