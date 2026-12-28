using System.Security.Claims;
using Cvecara.BLL.Servisi;
using Cvecara.DAL.Entiteti;
using Cvecara.Web.Modeli;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Cvecara.Web.Kontroleri
{
    /// <summary>Prijava, registracija i odjava.</summary>
    public class NalogController : Controller
    {
        private readonly KorisnikServis _korisnici;

        public NalogController(KorisnikServis korisnici)
        {
            _korisnici = korisnici;
        }

        [HttpGet]
        public IActionResult Prijava() => View(new PrijavaViewModel());

        [HttpPost]
        public async Task<IActionResult> Prijava(PrijavaViewModel model, string? returnUrl)
        {
            if (!ModelState.IsValid) return View(model);

            var korisnik = _korisnici.Prijava(model.Email, model.Lozinka);
            if (korisnik == null)
            {
                ModelState.AddModelError(string.Empty, "Pogrešan e-mail ili lozinka.");
                return View(model);
            }

            await PrijaviKorisnika(korisnik);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return korisnik.Uloga == Korisnik.UlogaAdmin
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Proizvodi");
        }

        [HttpGet]
        public IActionResult Registracija() => View(new RegistracijaViewModel());

        [HttpPost]
        public async Task<IActionResult> Registracija(RegistracijaViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var greska = _korisnici.Registracija(model.ImePrezime, model.Email, model.Lozinka);
            if (greska != null)
            {
                ModelState.AddModelError(string.Empty, greska);
                return View(model);
            }

            await PrijaviKorisnika(_korisnici.Prijava(model.Email, model.Lozinka)!);
            return RedirectToAction("Index", "Proizvodi");
        }

        [HttpPost]
        public async Task<IActionResult> Odjava()
        {
            await HttpContext.SignOutAsync();
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Pocetna");
        }

        public IActionResult ZabranjenPristup() => View();

        /// <summary>Upisuje podatke o korisniku (id, ime, uloga) u kolačić.</summary>
        private Task PrijaviKorisnika(Korisnik korisnik)
        {
            var podaci = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
                new(ClaimTypes.Name, korisnik.ImePrezime),
                new(ClaimTypes.Email, korisnik.Email),
                new(ClaimTypes.Role, korisnik.Uloga)
            };
            var identitet = new ClaimsIdentity(podaci, CookieAuthenticationDefaults.AuthenticationScheme);
            return HttpContext.SignInAsync(new ClaimsPrincipal(identitet));
        }
    }
}
