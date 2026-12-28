using Cvecara.BLL.Servisi;
using Cvecara.DAL.Entiteti;
using Cvecara.Web.Modeli;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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

            return View(new AdminPregledViewModel
            {
                BrojProizvoda = proizvodi.Count,
                BrojPorudzbina = porudzbine.Count,
                BrojNovih = porudzbine.Count(p => p.Status == StatusPorudzbine.Nova),
                Promet = porudzbine.Where(p => p.Status != StatusPorudzbine.Otkazana).Sum(p => p.Ukupno),
                MalaZaliha = proizvodi.Where(p => p.MalaZaliha).Select(p => new ProizvodViewModel(p)).ToList()
            });
        }

        // ---------- Proizvodi ----------

        public IActionResult Proizvodi() =>
            View(_proizvodi.VratiSve().Select(p => new ProizvodViewModel(p)).ToList());

        public IActionResult NoviCvet() => ProizvodForma(new ProizvodFormaViewModel(new Cvet()));

        public IActionResult NoviBuket() => ProizvodForma(new ProizvodFormaViewModel(new Buket()));

        public IActionResult IzmeniProizvod(int id)
        {
            var proizvod = _proizvodi.VratiPoId(id);
            return proizvod == null ? NotFound() : ProizvodForma(new ProizvodFormaViewModel(proizvod));
        }

        [HttpPost]
        public IActionResult SacuvajProizvod(ProizvodFormaViewModel model)
        {
            if (!ModelState.IsValid) return ProizvodForma(model);

            _proizvodi.Sacuvaj(model.UEntitet());
            TempData["Uspeh"] = "Proizvod je sačuvan.";
            return RedirectToAction(nameof(Proizvodi));
        }

        [HttpPost]
        public IActionResult ObrisiProizvod(int id)
        {
            PrikaziPoruku(_proizvodi.Obrisi(id), "Proizvod je obrisan.");
            return RedirectToAction(nameof(Proizvodi));
        }

        // Ista forma se koristi za cvet i buket
        private IActionResult ProizvodForma(ProizvodFormaViewModel model)
        {
            model.Kategorije = _kategorije.VratiSve().Select(k => new SelectListItem(k.Naziv, k.Id.ToString())).ToList();
            return View("ProizvodForma", model);
        }

        // ---------- Kategorije ----------

        public IActionResult Kategorije() =>
            View(_kategorije.VratiSve().Select(k => new KategorijaViewModel(k)).ToList());

        public IActionResult NovaKategorija() => View("KategorijaForma", new KategorijaViewModel());

        public IActionResult IzmeniKategoriju(int id)
        {
            var kategorija = _kategorije.VratiPoId(id);
            return kategorija == null ? NotFound() : View("KategorijaForma", new KategorijaViewModel(kategorija));
        }

        [HttpPost]
        public IActionResult SacuvajKategoriju(KategorijaViewModel model)
        {
            if (!ModelState.IsValid) return View("KategorijaForma", model);

            _kategorije.Sacuvaj(model.UEntitet());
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

        public IActionResult Porudzbine() =>
            View(_porudzbine.VratiSve().Select(p => new PorudzbinaViewModel(p)).ToList());

        public IActionResult Porudzbina(int id)
        {
            var porudzbina = _porudzbine.VratiPoId(id);
            return porudzbina == null ? NotFound() : View(new PorudzbinaViewModel(porudzbina));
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
