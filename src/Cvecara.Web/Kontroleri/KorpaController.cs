using System.Security.Claims;
using Cvecara.BLL;
using Cvecara.BLL.Servisi;
using Cvecara.DAL.Entiteti;
using Cvecara.Web.Modeli;
using Cvecara.Web.Pomocne;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cvecara.Web.Kontroleri
{
    /// <summary>Korpa (čuva se u sesiji) i poručivanje.</summary>
    [Authorize]
    public class KorpaController : Controller
    {
        private readonly ProizvodServis _proizvodi;
        private readonly PorudzbinaServis _porudzbine;

        public KorpaController(ProizvodServis proizvodi, PorudzbinaServis porudzbine)
        {
            _proizvodi = proizvodi;
            _porudzbine = porudzbine;
        }

        public IActionResult Index() => View(new KorpaViewModel(HttpContext.Session.VratiKorpu()));

        [HttpPost]
        public IActionResult Dodaj(int proizvodId, int kolicina = 1)
        {
            var proizvod = _proizvodi.VratiPoId(proizvodId);
            if (proizvod == null) return NotFound();

            var korpa = HttpContext.Session.VratiKorpu();
            var vecUKorpi = korpa.Stavke.FirstOrDefault(s => s.ProizvodId == proizvodId)?.Kolicina ?? 0;
            if (kolicina < 1 || vecUKorpi + kolicina > proizvod.Zaliha)
            {
                TempData["Greska"] = $"Na stanju je samo {proizvod.Zaliha} kom.";
                return RedirectToAction("Detalji", "Proizvodi", new { id = proizvodId });
            }

            korpa.Dodaj(proizvod, kolicina);
            HttpContext.Session.SacuvajKorpu(korpa);
            TempData["Uspeh"] = $"{proizvod.Naziv} je dodat u korpu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Ukloni(int proizvodId)
        {
            var korpa = HttpContext.Session.VratiKorpu();
            korpa.Ukloni(proizvodId);
            HttpContext.Session.SacuvajKorpu(korpa);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Porucivanje()
        {
            var korpa = HttpContext.Session.VratiKorpu();
            if (korpa.JePrazna) return RedirectToAction(nameof(Index));
            return View(new PorucivanjeViewModel { Ukupno = korpa.Ukupno, BrojArtikala = korpa.BrojArtikala });
        }

        [HttpPost]
        public IActionResult Porucivanje(PorucivanjeViewModel model)
        {
            var korpa = HttpContext.Session.VratiKorpu();
            model.Ukupno = korpa.Ukupno;
            model.BrojArtikala = korpa.BrojArtikala;
            if (!ModelState.IsValid) return View(model);

            var porudzbina = new Porudzbina
            {
                KorisnikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                Adresa = model.Adresa,
                Telefon = model.Telefon,
                DatumIsporuke = model.DatumIsporuke,
                TekstCestitke = model.TekstCestitke
            };
            var greska = _porudzbine.NapraviPorudzbinu(porudzbina, korpa);
            if (greska != null)
            {
                ModelState.AddModelError(string.Empty, greska);
                return View(model);
            }

            HttpContext.Session.SacuvajKorpu(new Korpa()); // isprazni korpu
            TempData["Uspeh"] = "Hvala! Vaša porudžbina je primljena.";
            return RedirectToAction("Index", "Porudzbine");
        }
    }
}
