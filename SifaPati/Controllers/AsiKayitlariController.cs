using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Data;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    [Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
    [Route("Hayvanlarim/{hayvanId:int}/AsiKayitlari")]
    public class AsiKayitlariController(AsiKaydiService asilar, UserManager<IdentityUser> kullanicilar) : Controller
    {
        private string SahipId => kullanicilar.GetUserId(User)
            ?? throw new InvalidOperationException("Oturumda kullanıcı kimliği bulunamadı.");

        [HttpGet("")]
        public Task<IActionResult> Index([FromRoute] int hayvanId, CancellationToken iptal) =>
            SayfayiGosterAsync(hayvanId, null, null, iptal);

        [HttpGet("Duzenle/{kayitId:int}")]
        public Task<IActionResult> Duzenle([FromRoute] int hayvanId, [FromRoute] int kayitId, CancellationToken iptal) =>
            SayfayiGosterAsync(hayvanId, kayitId, null, iptal);

        [HttpPost("Kaydet/{kayitId:int?}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Kaydet([FromRoute] int hayvanId, [FromRoute] int? kayitId,
            [Bind(Prefix = "Form")] AsiKaydiFormu form, CancellationToken iptal)
        {
            if (ModelState.IsValid && form.YapildigiTarih is DateOnly uygulama && form.SonrakiDozTarihi is DateOnly sonrakiDoz)
            {
                var sonuc = await asilar.KaydetAsync(SahipId, hayvanId, kayitId, form.AsiAdi, uygulama, sonrakiDoz, iptal);
                if (!sonuc.Bulundu) return NotFound();
                if (sonuc.Hata == null) return RedirectToAction(nameof(Index), new { hayvanId });
                ModelState.AddModelError(string.Empty, sonuc.Hata);
            }
            return await SayfayiGosterAsync(hayvanId, kayitId, form, iptal);
        }

        [HttpPost("Sil/{kayitId:int}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil([FromRoute] int hayvanId, [FromRoute] int kayitId, CancellationToken iptal)
        {
            if (!await asilar.SilAsync(SahipId, hayvanId, kayitId, iptal)) return NotFound();
            return RedirectToAction(nameof(Index), new { hayvanId });
        }

        private async Task<IActionResult> SayfayiGosterAsync(int hayvanId, int? kayitId, AsiKaydiFormu? form, CancellationToken iptal)
        {
            var hayvan = await asilar.DefteriGetirAsync(SahipId, hayvanId, iptal);
            if (hayvan == null) return NotFound();
            if (kayitId.HasValue)
            {
                var kayit = hayvan.AsiKayitlari.Find(a => a.AsiKaydiId == kayitId);
                if (kayit == null) return NotFound();
                form ??= new AsiKaydiFormu
                {
                    AsiAdi = kayit.AsiAdi, YapildigiTarih = kayit.YapildigiTarih, SonrakiDozTarihi = kayit.SonrakiDozTarihi
                };
            }
            return View("Index", new AsiKayitlariSayfasi(hayvan, form ?? new AsiKaydiFormu(), kayitId));
        }
    }
}
