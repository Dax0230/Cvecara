using Cvecara.DAL.Entiteti;

namespace Cvecara.Web.Modeli
{
    /// <summary>Proizvod za prikaz: kartica, detalji i tabela u admin panelu.</summary>
    public class ProizvodViewModel
    {
        public int Id { get; }
        public string Naziv { get; }
        public string? Opis { get; }
        public decimal Cena { get; }
        public int Zaliha { get; }
        public string? Slika { get; }
        public string? Kategorija { get; }
        public string Tip { get; }

        public string? Boja { get; }        // samo za cvet
        public int? BrojCvetova { get; }    // samo za buket

        public ProizvodViewModel(Proizvod proizvod)
        {
            Id = proizvod.Id;
            Naziv = proizvod.Naziv;
            Opis = proizvod.Opis;
            Cena = proizvod.Cena;
            Zaliha = proizvod.Zaliha;
            Slika = proizvod.Slika;
            Kategorija = proizvod.Kategorija?.Naziv;
            Tip = proizvod.Tip;
            Boja = (proizvod as Cvet)?.Boja;
            BrojCvetova = (proizvod as Buket)?.BrojCvetova;
        }
    }
}
