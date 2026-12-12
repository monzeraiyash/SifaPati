using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HizmetlerController(HizmetService hizmetService) : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken iptalBelirteci)
        {
            var hizmetler = await hizmetService.ListeleAsync(iptalBelirteci);
            return View(hizmetler);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View("Form", new HizmetFormu());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(HizmetFormu form, CancellationToken iptalBelirteci)
        {
            if (!ModelState.IsValid || form.SureDakika is not int sureDakika)
            {
                return View("Form", form);
            }

            await hizmetService.EkleAsync(form.HizmetAdi, sureDakika, form.UcretiOku(), iptalBelirteci);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle([FromRoute] int id, CancellationToken iptalBelirteci)
        {
            var hizmet = await hizmetService.GetirAsync(id, iptalBelirteci);
            if (hizmet == null) return NotFound();

            return View("Form", new HizmetFormu
            {
                HizmetAdi = hizmet.HizmetAdi,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR"))
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle([FromRoute] int id, HizmetFormu form, CancellationToken iptalBelirteci)
        {
            if (!ModelState.IsValid || form.SureDakika is not int sureDakika)
            {
                if (await hizmetService.GetirAsync(id, iptalBelirteci) == null) return NotFound();
                return View("Form", form);
            }

            var guncellendi = await hizmetService.GuncelleAsync(id, form.HizmetAdi, sureDakika, form.UcretiOku(), iptalBelirteci);
            if (!guncellendi) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sil([FromRoute] int id, CancellationToken iptalBelirteci)
        {
            var hizmet = await hizmetService.GetirAsync(id, iptalBelirteci);
            if (hizmet == null) return NotFound();
            return View(hizmet);
        }

        [HttpPost, ActionName(nameof(Sil))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla([FromRoute] int id, CancellationToken iptalBelirteci)
        {
            try
            {
                if (!await hizmetService.SilAsync(id, iptalBelirteci)) return NotFound();
            }
            catch (Microsoft.Data.SqlClient.SqlException hata) when (hata.Number == 547)
            {
                Response.StatusCode = StatusCodes.Status409Conflict;
                ModelState.AddModelError(string.Empty, "Randevu kaydı bulunan bir hizmet silinemez.");
                return await Sil(id, iptalBelirteci);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
