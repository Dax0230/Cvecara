namespace Cvecara.DAL.Entiteti
{
    /// <summary>Stavka porudžbine. Cena se pamti u trenutku kupovine.</summary>
    public class StavkaPorudzbine
    {
        public int Id { get; set; }
        public int Kolicina { get; set; }
        public decimal Cena { get; set; }

        public int PorudzbinaId { get; set; }
        public Porudzbina? Porudzbina { get; set; }

        public int ProizvodId { get; set; }
        public Proizvod? Proizvod { get; set; }
    }
}
