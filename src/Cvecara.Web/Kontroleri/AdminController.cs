using Cvecara.BLL.Servisi;
using Cvecara.DAL.Entiteti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cvecara.Web.Kontroleri
{
    /// <summary>Admin panel: pregled, proizvodi, kategorije i porudžbine. Pristup ima samo uloga Admin.</summary>
    [Authorize(Roles = Korisnik.UlogaAdmin)]
    public class AdminController : Controller
    {
        private readonly ProizvodServis _proizvodi;
        private readonly KategorijaServis _kategorije;
        private readonly PorudzbinaServis _porudzbine;

        public AdminController(ProizvodServis proizvodi, KategorijaServis kategorije, PorudzbinaServis porudzbine)
        {
            _proizvodi = proizvodi;
            _kategorije = kategorije;
            _porudzbine = porudzbine;
        }

        // ---------- Pregled (osnovni izveštaj) ----------

        public IActionResult Index()
        {
            var proizvodi = _proizvodi.VratiSve();
            var porudzbine = _porudzbine.VratiSve();

            ViewBag.BrojProizvoda = proizvodi.Count;
            ViewBag.BrojPorudzbina = porudzbine.Count;
            ViewBag.BrojNovih = porudzbine.Count(p => p.Status == StatusPorudzbine.Nova);
            ViewBag.Promet = porudzbine.Where(p => p.Status != StatusPorudzbine.Otkazana).Sum(p => p.Ukupno);
            return View(proizvodi.Where(p => p.MalaZaliha).ToList());
        }

        // ---------- Proizvodi ----------

        public IActionResult Proizvodi() => View(_proizvodi.VratiSve());

        public IActionResult NoviCvet() => ProizvodForma(new Cvet());

        public IActionResult NoviBuket() => ProizvodForma(new Buket());

        public IActionResult IzmeniProizvod(int id)
        {
            var proizvod = _proizvodi.VratiPoId(id);
            return proizvod == null ? NotFound() : ProizvodForma(proizvod);
        }

        [HttpPost]
        public IActionResult SacuvajCvet(Cvet cvet) => SacuvajProizvod(cvet);

        [HttpPost]
        public IActionResult SacuvajBuket(Buket buket) => SacuvajProizvod(buket);

        [HttpPost]
        public IActionResult ObrisiProizvod(int id)
        {
            PrikaziPoruku(_proizvodi.Obrisi(id), "Proizvod je obrisan.");
            return RedirectToAction(nameof(Proizvodi));
        }

        // Zajednički kod za cvet i buket
        private IActionResult ProizvodForma(Proizvod proizvod)
        {
            ViewBag.Kategorije = _kategorije.VratiSve();
            return View("ProizvodForma", proizvod);
        }

        private IActionResult SacuvajProizvod(Proizvod proizvod)
        {
            if (!ModelState.IsValid) return ProizvodForma(proizvod);

            _proizvodi.Sacuvaj(proizvod);
            TempData["Uspeh"] = "Proizvod je sačuvan.";
            return RedirectToAction(nameof(Proizvodi));
        }

        // ---------- Kategorije ----------

        public IActionResult Kategorije() => View(_kategorije.VratiSve());

        public IActionResult NovaKategorija() => View("KategorijaForma", new Kategorija());

        public IActionResult IzmeniKategoriju(int id)
        {
            var kategorija = _kategorije.VratiPoId(id);
            return kategorija == null ? NotFound() : View("KategorijaForma", kategorija);
        }

        [HttpPost]
        public IActionResult SacuvajKategoriju(Kategorija kategorija)
        {
            if (!ModelState.IsValid) return View("KategorijaForma", kategorija);

            _kategorije.Sacuvaj(kategorija);
            TempData["Uspeh"] = "Kategorija je sačuvana.";
            return RedirectToAction(nameof(Kategorije));
        }

        [HttpPost]
        public IActionResult ObrisiKategoriju(int id)
        {
            PrikaziPoruku(_kategorije.Obrisi(id), "Kategorija je obrisana.");
            return RedirectToAction(nameof(Kategorije));
        }

        // ---------- Porudžbine ----------

        public IActionResult Porudzbine() => View(_porudzbine.VratiSve());

        public IActionResult Porudzbina(int id)
        {
            var porudzbina = _porudzbine.VratiPoId(id);
            return porudzbina == null ? NotFound() : View(porudzbina);
        }

        [HttpPost]
        public IActionResult PromeniStatus(int id, StatusPorudzbine status)
        {
            _porudzbine.PromeniStatus(id, status);
            TempData["Uspeh"] = "Status porudžbine je promenjen.";
            return RedirectToAction(nameof(Porudzbina), new { id });
        }

        /// <summary>Poruka na vrhu sledeće stranice: crvena ako ima greške, inače zelena.</summary>
        private void PrikaziPoruku(string? greska, string uspeh)
        {
            if (greska != null) TempData["Greska"] = greska;
            else TempData["Uspeh"] = uspeh;
        }
    }
}
