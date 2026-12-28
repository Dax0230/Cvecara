namespace Cvecara.Web.Modeli
{
    /// <summary>Početna stranica admin panela (osnovni izveštaj).</summary>
    public class AdminPregledViewModel
    {
        public int BrojProizvoda { get; set; }
        public int BrojPorudzbina { get; set; }
        public int BrojNovih { get; set; }
        public decimal Promet { get; set; }
        public List<ProizvodViewModel> MalaZaliha { get; set; } = new();
    }
}
