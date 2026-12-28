namespace Cvecara.DAL.Entiteti
{
    /// <summary>Kategorija proizvoda (npr. Ruže, Sobno cveće, Buketi).</summary>
    public class Kategorija
    {
        public int Id { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        public List<Proizvod> Proizvodi { get; set; } = new();
    }
}
