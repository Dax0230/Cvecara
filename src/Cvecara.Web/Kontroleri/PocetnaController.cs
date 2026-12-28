using Cvecara.BLL.Servisi;
using Cvecara.Web.Modeli;
using Microsoft.AspNetCore.Mvc;

namespace Cvecara.Web.Kontroleri
{
    /// <summary>Početna stranica, kontakt i stranica za grešku.</summary>
    public class PocetnaController : Controller
    {
        private readonly ProizvodServis _proizvodi;

        public PocetnaController(ProizvodServis proizvodi)
        {
            _proizvodi = proizvodi;
        }

        // Na početnoj strani: 4 proizvoda koja su na stanju
        public IActionResult Index() => View(_proizvodi.VratiSve()
            .Where(p => p.Zaliha > 0)
            .Take(4)
            .Select(p => new ProizvodViewModel(p))
            .ToList());

        public IActionResult Kontakt() => View();

        public IActionResult Greska() => View();
    }
}
