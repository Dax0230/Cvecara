using Cvecara.DAL.Entiteti;
using Microsoft.EntityFrameworkCore;

namespace Cvecara.DAL
{
    /// <summary>Veza sa bazom: svaka DbSet lista je jedna tabela. Bazu pravi skripta database/Cvecara.sql.</summary>
    public class CvecaraKontekst : DbContext
    {
        public CvecaraKontekst(DbContextOptions<CvecaraKontekst> opcije) : base(opcije)
        {
        }

        public DbSet<Kategorija> Kategorije { get; set; }
        public DbSet<Proizvod> Proizvodi { get; set; }
        public DbSet<Korisnik> Korisnici { get; set; }
        public DbSet<Porudzbina> Porudzbine { get; set; }
        public DbSet<StavkaPorudzbine> StavkePorudzbine { get; set; }

        protected override void OnModelCreating(ModelBuilder model)
        {
            // Cvet i Buket su u istoj tabeli Proizvodi, a kolona TipProizvoda ih razlikuje
            model.Entity<Proizvod>()
                .HasDiscriminator<string>("TipProizvoda")
                .HasValue<Cvet>("Cvet")
                .HasValue<Buket>("Buket");

            // Status se u bazi čuva kao tekst (npr. "Nova"), a ne kao broj
            model.Entity<Porudzbina>().Property(p => p.Status).HasConversion<string>();
        }

        // Svi iznosi u bazi su decimal(10,2)
        protected override void ConfigureConventions(ModelConfigurationBuilder podesavanja)
        {
            podesavanja.Properties<decimal>().HavePrecision(10, 2);
        }
    }
}
