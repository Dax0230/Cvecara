namespace Cvecara.DAL.Entiteti
{
    /// <summary>Pojedinačni cvet.</summary>
    public class Cvet : Proizvod
    {
        public string? Boja { get; set; }

        public override string Tip => "Cvet";
    }
}
