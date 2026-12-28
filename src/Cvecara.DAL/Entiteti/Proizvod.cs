namespace Cvecara.DAL.Entiteti
{
    /// <summary>
    /// Apstraktna klasa za sve proizvode. Nasleđuju je Cvet i Buket.
    /// </summary>
    public abstract class Proizvod
    {
        public int Id { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        public decimal Cena { get; set; }

        public int Zaliha { get; set; }

        public string? Slika { get; set; }

        public int KategorijaId { get; set; }
        public Kategorija? Kategorija { get; set; }

        /// <summary>Naziv tipa za prikaz. Svaka podklasa vraća svoj naziv (polimorfizam).</summary>
        public abstract string Tip { get; }

        public bool MalaZaliha => Zaliha < 5;

        /// <summary>Umanjuje zalihu pri porudžbini.</summary>
        public void SmanjiZalihu(int kolicina)
        {
            if (kolicina > Zaliha)
                throw new InvalidOperationException($"Nema dovoljno proizvoda '{Naziv}' na stanju.");
            Zaliha -= kolicina;
        }
    }
}
