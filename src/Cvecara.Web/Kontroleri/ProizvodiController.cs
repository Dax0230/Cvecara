using Cvecara.BLL.Servisi;
using Microsoft.AspNetCore.Mvc;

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
            ViewBag.Kategorije = _kategorije.VratiSve();
            ViewBag.Pretraga = pretraga;
            ViewBag.KategorijaId = kategorijaId;
            return View(_proizvodi.Pretrazi(pretraga, kategorijaId));
        }

        public IActionResult Detalji(int id)
        {
            var proizvod = _proizvodi.VratiPoId(id);
            if (proizvod == null) return NotFound();
            return View(proizvod);
        }
    }
}
