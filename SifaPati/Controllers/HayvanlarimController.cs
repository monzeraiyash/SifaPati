using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Data;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    [Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
    public class HayvanlarimController(EvcilHayvanService hayvanlar, UserManager<IdentityUser> kullanicilar) : Controller
    {
        private string SahipId => kullanicilar.GetUserId(User)
            ?? throw new InvalidOperationException("Oturumda kullanıcı kimliği bulunamadı.");

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken iptal)
            => View(await hayvanlar.ListeleAsync(SahipId, iptal));

        [HttpGet]
        public IActionResult Ekle() => View("Form", new EvcilHayvanFormu());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(EvcilHayvanFormu form, CancellationToken iptal)
        {
            if (!ModelState.IsValid) return View("Form", form);
            await hayvanlar.EkleAsync(SahipId, form, iptal);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle([FromRoute] int id, CancellationToken iptal)
        {
            var hayvan = await hayvanlar.GetirAsync(SahipId, id, iptal);
            if (hayvan == null) return NotFound();
            return View("Form", new EvcilHayvanFormu
            {
                Ad = hayvan.Ad, Tur = hayvan.Tur, Irk = hayvan.Irk,
                DogumTarihi = hayvan.DogumTarihi,
                Kilo = hayvan.Kilo.ToString("0.###", CultureInfo.GetCultureInfo("tr-TR"))
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle([FromRoute] int id, EvcilHayvanFormu form, CancellationToken iptal)
        {
            if (!ModelState.IsValid)
            {
                if (await hayvanlar.GetirAsync(SahipId, id, iptal) == null) return NotFound();
                return View("Form", form);
            }
            if (!await hayvanlar.GuncelleAsync(SahipId, id, form, iptal)) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Sil([FromRoute] int id, CancellationToken iptal)
        {
            var hayvan = await hayvanlar.GetirAsync(SahipId, id, iptal);
            if (hayvan == null) return NotFound();
            return View(hayvan);
        }

        [HttpPost, ActionName(nameof(Sil)), ValidateAntiForgeryToken]
        public async Task<IActionResult> SilOnayla([FromRoute] int id, CancellationToken iptal)
        {
            try
            {
                if (!await hayvanlar.SilAsync(SahipId, id, iptal)) return NotFound();
            }
            catch (Microsoft.Data.SqlClient.SqlException hata) when (hata.Number == 547)
            {
                Response.StatusCode = StatusCodes.Status409Conflict;
                ModelState.AddModelError(string.Empty, "Randevu kaydı bulunan bir hayvan silinemez.");
                return await Sil(id, iptal);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
