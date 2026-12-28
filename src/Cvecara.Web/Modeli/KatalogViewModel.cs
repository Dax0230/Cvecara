using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cvecara.Web.Modeli
{
    /// <summary>Stranica Proizvodi: rezultat pretrage i uslovi po kojima je tražena.</summary>
    public class KatalogViewModel
    {
        public List<ProizvodViewModel> Proizvodi { get; set; } = new();
        public List<SelectListItem> Kategorije { get; set; } = new();
        public string? Pretraga { get; set; }
        public int? KategorijaId { get; set; }
    }
}
