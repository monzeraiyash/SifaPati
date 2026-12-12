using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinerlerController(VeterinerService veterinerService, HizmetService hizmetService) : Controller
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(CancellationToken iptalBelirteci)
        {
            var veterinerler = await veterinerService.ListeleAsync(iptalBelirteci);
            return View(veterinerler);
        }

        [HttpGet]
        public async Task<IActionResult> Ekle(CancellationToken iptalBelirteci)
        {
            return await FormuGosterAsync(new VeterinerEkleFormu(), iptalBelirteci);
        }

        private async Task<ViewResult> FormuGosterAsync(VeterinerFormu form, CancellationToken iptalBelirteci)
        {
            form.UzmanlikSecenekleri = await veterinerService.UzmanliklariListeleAsync(iptalBelirteci);
            form.HizmetSecenekleri = await hizmetService.ListeleAsync(iptalBelirteci);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(VeterinerEkleFormu form, CancellationToken iptalBelirteci)
        {
            if (!ModelState.IsValid) return await FormuGosterAsync(form, iptalBelirteci);

            var hata = await veterinerService.EkleAsync(form.AdSoyad, form.Eposta, form.SecilenUzmanliklar,
                form.SecilenHizmetler, iptalBelirteci);
            if (hata == null) return RedirectToAction(nameof(Index));

            ModelState.AddModelError(string.Empty, hata);
            return await FormuGosterAsync(form, iptalBelirteci);
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle([FromRoute] int id, CancellationToken iptalBelirteci)
        {
            var veteriner = await veterinerService.GetirAsync(id, iptalBelirteci);
            if (veteriner == null) return NotFound();
            return await FormuGosterAsync(new VeterinerFormu
            {
                AdSoyad = veteriner.AdSoyad,
                SecilenUzmanliklar = veteriner.UzmanlikAlanlari.Select(alan => alan.UzmanlikAlaniId).ToArray(),
                SecilenHizmetler = veteriner.Hizmetler.Select(h => h.HizmetId).ToArray()
            }, iptalBelirteci);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle([FromRoute] int id, VeterinerFormu form, CancellationToken iptalBelirteci)
        {
            if (!ModelState.IsValid)
            {
                if (await veterinerService.GetirAsync(id, iptalBelirteci) == null) return NotFound();
                return await FormuGosterAsync(form, iptalBelirteci);
            }

            var sonuc = await veterinerService.GuncelleAsync(id, form.AdSoyad, form.SecilenUzmanliklar,
                form.SecilenHizmetler, iptalBelirteci);
            if (!sonuc.Bulundu) return NotFound();
            if (sonuc.Hata != null)
            {
                ModelState.AddModelError(string.Empty, sonuc.Hata);
                return await FormuGosterAsync(form, iptalBelirteci);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sil([FromRoute] int id, CancellationToken iptalBelirteci)
        {
            var veteriner = await veterinerService.GetirAsync(id, iptalBelirteci);
            if (veteriner == null) return NotFound();
            return View(veteriner);
        }

        [HttpPost, ActionName(nameof(Sil))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla([FromRoute] int id, CancellationToken iptalBelirteci)
        {
            Microsoft.AspNetCore.Identity.IdentityResult? sonuc;
            try
            {
                sonuc = await veterinerService.SilAsync(id, iptalBelirteci);
            }
            catch (Microsoft.Data.SqlClient.SqlException hata) when (hata.Number == 547)
            {
                Response.StatusCode = StatusCodes.Status409Conflict;
                ModelState.AddModelError(string.Empty, "Randevu kaydı bulunan bir hekim silinemez.");
                return await Sil(id, iptalBelirteci);
            }
            if (sonuc == null) return NotFound();
            if (sonuc.Succeeded) return RedirectToAction(nameof(Index));

            var veteriner = await veterinerService.GetirAsync(id, iptalBelirteci);
            if (veteriner == null) return NotFound();
            Response.StatusCode = StatusCodes.Status409Conflict;
            ModelState.AddModelError(string.Empty, "Hesap bilgileri değişti. Kaydı kontrol edip tekrar deneyin.");
            return View("Sil", veteriner);
        }
    }
}
