namespace Cvecara.DAL.Entiteti
{
    /// <summary>Statusi porudžbine: Nova → U pripremi → Isporučena, ili Otkazana.</summary>
    public enum StatusPorudzbine
    {
        Nova,
        UPripremi,
        Isporucena,
        Otkazana
    }

    /// <summary>Porudžbina sa adresom, datumom isporuke i tekstom čestitke.</summary>
    public class Porudzbina
    {
        public int Id { get; set; }
        public DateTime DatumKreiranja { get; set; } = DateTime.Now;
        public string Adresa { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public DateTime DatumIsporuke { get; set; }
        public string? TekstCestitke { get; set; }
        public StatusPorudzbine Status { get; set; } = StatusPorudzbine.Nova;
        public decimal Ukupno { get; set; }

        public int KorisnikId { get; set; }
        public Korisnik? Korisnik { get; set; }

        public List<StavkaPorudzbine> Stavke { get; set; } = new();

        /// <summary>Računa ukupan iznos na osnovu stavki.</summary>
        public void IzracunajUkupno()
        {
            Ukupno = Stavke.Sum(s => s.Cena * s.Kolicina);
        }
    }
}
