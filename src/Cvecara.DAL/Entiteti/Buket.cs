namespace Cvecara.DAL.Entiteti
{
    /// <summary>Buket sastavljen od više cvetova.</summary>
    public class Buket : Proizvod
    {
        public int BrojCvetova { get; set; }

        public override string Tip => "Buket";
    }
}
