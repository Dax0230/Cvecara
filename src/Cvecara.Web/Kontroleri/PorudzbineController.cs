using System.Security.Claims;
using Cvecara.BLL.Servisi;
using Cvecara.Web.Modeli;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cvecara.Web.Kontroleri
{
    /// <summary>Porudžbine prijavljenog kupca.</summary>
    [Authorize]
    public class PorudzbineController : Controller
    {
        private readonly PorudzbinaServis _porudzbine;

        public PorudzbineController(PorudzbinaServis porudzbine)
        {
            _porudzbine = porudzbine;
        }

        // Id prijavljenog korisnika (upisan u kolačić pri prijavi)
        private int KorisnikId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public IActionResult Index() =>
            View(_porudzbine.VratiPoKorisniku(KorisnikId).Select(p => new PorudzbinaViewModel(p)).ToList());

        public IActionResult Detalji(int id)
        {
            var porudzbina = _porudzbine.VratiPoId(id);
            // Kupac može da vidi samo svoje porudžbine
            if (porudzbina == null || porudzbina.KorisnikId != KorisnikId) return NotFound();
            return View(new PorudzbinaViewModel(porudzbina));
        }
    }
}
