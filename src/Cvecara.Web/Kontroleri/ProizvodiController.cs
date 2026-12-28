using Cvecara.BLL.Servisi;
using Cvecara.Web.Modeli;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cvecara.Web.Kontroleri
{
    /// <summary>Katalog: lista sa pretragom i filterom po kategoriji, i detalji proizvoda.</summary>
    public class ProizvodiController : Controller
    {
        private readonly ProizvodServis _proizvodi;
        private readonly KategorijaServis _kategorije;

        public ProizvodiController(ProizvodServis proizvodi, KategorijaServis kategorije)
        {
            _proizvodi = proizvodi;
            _kategorije = kategorije;
        }

        public IActionResult Index(string? pretraga, int? kategorijaId)
        {
            return View(new KatalogViewModel
            {
                Proizvodi = _proizvodi.Pretrazi(pretraga, kategorijaId).Select(p => new ProizvodViewModel(p)).ToList(),
                Kategorije = _kategorije.VratiSve().Select(k => new SelectListItem(k.Naziv, k.Id.ToString())).ToList(),
                Pretraga = pretraga,
                KategorijaId = kategorijaId
            });
        }

        public IActionResult Detalji(int id)
        {
            var proizvod = _proizvodi.VratiPoId(id);
            if (proizvod == null) return NotFound();
            return View(new ProizvodViewModel(proizvod));
        }
    }
}
