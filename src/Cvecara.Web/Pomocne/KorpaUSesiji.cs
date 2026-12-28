using System.Text.Json;
using Cvecara.BLL;

namespace Cvecara.Web.Pomocne
{
    /// <summary>Čuvanje korpe u sesiji kao JSON.</summary>
    public static class KorpaUSesiji
    {
        private const string Kljuc = "Korpa";

        public static Korpa VratiKorpu(this ISession sesija)
        {
            var json = sesija.GetString(Kljuc);
            return json == null ? new Korpa() : JsonSerializer.Deserialize<Korpa>(json) ?? new Korpa();
        }

        public static void SacuvajKorpu(this ISession sesija, Korpa korpa) =>
            sesija.SetString(Kljuc, JsonSerializer.Serialize(korpa));

        /// <summary>Broj artikala u korpi, za prikaz u meniju.</summary>
        public static int BrojArtikala(this ISession sesija) => sesija.VratiKorpu().BrojArtikala;
    }
}
