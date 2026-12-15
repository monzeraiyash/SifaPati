using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Data;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    [Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu + ",Veteriner")]
    public class RandevularimController(RandevuService randevular, EvcilHayvanService hayvanlar,
        HizmetService hizmetler, UserManager<IdentityUser> kullanicilar) : RandevuKararlariController(randevular, hekimOlarak: true)
    {
        private string SahipId => kullanicilar.GetUserId(User)
            ?? throw new InvalidOperationException("Oturumda kullanıcı kimliği bulunamadı.");

        public override async Task<IActionResult> Index(CancellationToken iptal)
        {
            var hekimRandevulari = User.IsInRole("Veteriner")
                ? await Randevular.YonetimListesiAsync(User, hekimOlarak: true, iptal) : null;
            var hayvanRandevulari = User.IsInRole(UyeKullaniciYoneticisi.UyeRolu)
                ? await Randevular.ListeleAsync(SahipId, iptal) : null;
            return View("Index", new RandevularimSayfasi(hekimRandevulari, hayvanRandevulari));
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Veteriner")]
        public Task<IActionResult> Onayla([FromRoute] int id, [FromForm] int? surum, CancellationToken iptal) =>
            KarariKaydetAsync(id, RandevuDurumu.Onaylandi, surum, iptal);

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Veteriner")]
        public Task<IActionResult> Reddet([FromRoute] int id, [FromForm] int? surum, CancellationToken iptal) =>
            KarariKaydetAsync(id, RandevuDurumu.Reddedildi, surum, iptal);

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Veteriner")]
        public async Task<IActionResult> Tamamla([FromRoute] int id, [FromForm] int? surum, CancellationToken iptal)
        {
            if (surum is null or < 0) return GecersizSurum();
            var sonuc = await Randevular.TamamlaAsync(User, id, surum.Value, iptal);
            if (sonuc == RandevuIslemSonucu.Bulunamadi) return NotFound();
            if (sonuc == RandevuIslemSonucu.DurumUyusmazligi)
                return await DurumUyusmazligiAsync("Randevunun güncel durumunu kontrol edin. Yalnızca onaylanmış bir randevu tamamlanabilir.", iptal);
            return RedirectToAction(nameof(MuayeneNotu), new { id });
        }

        [HttpGet, Authorize(Roles = "Veteriner")]
        public async Task<IActionResult> MuayeneNotu([FromRoute] int id, CancellationToken iptal)
        {
            var randevu = await Randevular.HekiminRandevusunuGetirAsync(User, id, iptal);
            if (randevu == null) return NotFound();
            if (randevu.Durum != RandevuDurumu.Tamamlandi)
                return await DurumUyusmazligiAsync("Muayene notu için randevu tamamlanmış olmalıdır.", iptal);
            var form = new MuayeneNotuFormu { Not = randevu.MuayeneNotu, Surum = randevu.MuayeneNotuSurumu };
            return View(new MuayeneNotuSayfasi(randevu, form));
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Veteriner")]
        public async Task<IActionResult> MuayeneNotu([FromRoute] int id, [Bind(Prefix = "Form")] MuayeneNotuFormu form,
            CancellationToken iptal)
        {
            if (ModelState.IsValid && await Randevular.MuayeneNotunuKaydetAsync(User, id, form.Not!, form.Surum!.Value, iptal))
            {
                TempData["Bildirim"] = "Muayene notu kaydedildi.";
                return RedirectToAction(nameof(Index));
            }

            var randevu = await Randevular.HekiminRandevusunuGetirAsync(User, id, iptal);
            if (randevu == null) return NotFound();
            if (randevu.Durum != RandevuDurumu.Tamamlandi)
                return await DurumUyusmazligiAsync("Muayene notu için randevu tamamlanmış olmalıdır.", iptal);
            if (form.Surum != randevu.MuayeneNotuSurumu)
            {
                Response.StatusCode = StatusCodes.Status409Conflict;
                form.Surum = randevu.MuayeneNotuSurumu;
                ModelState.Remove("Form.Surum");
                ModelState.AddModelError(string.Empty, "Not bu sayfa açıldıktan sonra değişti. Kayıtlı notu kontrol edip tekrar kaydedin.");
            }
            return View(new MuayeneNotuSayfasi(randevu, form));
        }

        private async Task<IActionResult> DurumUyusmazligiAsync(string uyari, CancellationToken iptal)
        {
            Response.StatusCode = StatusCodes.Status409Conflict;
            ViewData["Uyari"] = uyari;
            return await Index(iptal);
        }

        [HttpGet, Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
        public Task<IActionResult> Al(int? hayvanId, int? hizmetId, DateOnly? tarih, CancellationToken iptal) =>
            AramayiGosterAsync(new RandevuAramasi { HayvanId = hayvanId, HizmetId = hizmetId, Tarih = tarih }, iptal);

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
        public Task<IActionResult> Kaydet(RandevuTalebi talep, CancellationToken iptal) =>
            TalebiKaydetAsync(talep, null, iptal);

        [HttpGet, Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
        public async Task<IActionResult> Duzenle([FromRoute] int id, int? hayvanId, int? hizmetId, DateOnly? tarih, CancellationToken iptal)
        {
            var mevcut = await Randevular.SahibineGetirAsync(SahipId, id, iptal);
            if (mevcut == null) return NotFound();
            if (mevcut.Durum == RandevuDurumu.Tamamlandi)
                return await DurumUyusmazligiAsync("Tamamlanan randevunun muayene kaydı korunur.", iptal);
            var secim = new RandevuAramasi
            {
                HayvanId = hayvanId ?? mevcut.EvcilHayvanId, HizmetId = hizmetId ?? mevcut.HizmetId, Tarih = tarih ?? mevcut.Tarih
            };
            return await AramayiGosterAsync(secim, iptal, mevcut);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
        public async Task<IActionResult> Guncelle([FromRoute] int id, [FromForm] int? surum, RandevuTalebi talep, CancellationToken iptal)
        {
            if (surum is null or < 0) return GecersizSurum();
            var mevcut = await Randevular.SahibineGetirAsync(SahipId, id, iptal);
            if (mevcut == null) return NotFound();
            if (mevcut.Surum != surum || mevcut.Durum == RandevuDurumu.Tamamlandi)
                return await DurumUyusmazligiAsync("Randevu değişti. Güncel kaydı kontrol edin.", iptal);
            return await TalebiKaydetAsync(talep, mevcut, iptal);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
        public async Task<IActionResult> Sil([FromRoute] int id, [FromForm] int? surum, CancellationToken iptal)
        {
            if (surum is null or < 0) return GecersizSurum();
            if (!await Randevular.SilAsync(SahipId, id, surum.Value, iptal))
            {
                if (await Randevular.SahibineGetirAsync(SahipId, id, iptal) == null) return NotFound();
                return await DurumUyusmazligiAsync("Randevu değişti veya tamamlandı. Güncel kaydı kontrol edin.", iptal);
            }
            TempData["Bildirim"] = "Randevu silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> TalebiKaydetAsync(RandevuTalebi talep, Randevu? mevcut, CancellationToken iptal)
        {
            if (ModelState.IsValid)
            {
                var hata = await Randevular.KaydetAsync(SahipId, talep.HayvanId!.Value, talep.HizmetId!.Value,
                    talep.VeterinerId!.Value, talep.Tarih!.Value, talep.Saat!.Value,
                    talep.GosterilenSure!.Value, talep.GosterilenUcret!.Value, iptal, mevcut?.RandevuId, mevcut?.Surum ?? 0);
                if (hata == null)
                {
                    TempData["Bildirim"] = mevcut == null ? "Randevu talebiniz alındı. Onay bekliyor." : "Randevu güncellendi. Onay bekliyor.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, hata);
            }
            return await AramayiGosterAsync(talep, iptal, mevcut);
        }

        private async Task<IActionResult> AramayiGosterAsync(RandevuAramasi secim, CancellationToken iptal, Randevu? mevcut = null)
        {
            var hayvanListesi = await hayvanlar.ListeleAsync(SahipId, iptal);
            if (secim.HayvanId.HasValue && !hayvanListesi.Any(h => h.EvcilHayvanId == secim.HayvanId))
                return NotFound();
            var hizmetListesi = await hizmetler.ListeleAsync(iptal);
            if (secim.HizmetId.HasValue && !hizmetListesi.Any(h => h.HizmetId == secim.HizmetId))
                ModelState.AddModelError(string.Empty, "Seçilen hizmet artık mevcut değil.");
            if (secim.Tarih < RandevuService.Bugun)
                ModelState.AddModelError(string.Empty, "Bugünü veya sonraki bir tarihi seçin.");

            var arandi = secim.HayvanId.HasValue && secim.HizmetId.HasValue && secim.Tarih.HasValue;
            var saatler = arandi
                ? await Randevular.UygunSaatleriGetirAsync(SahipId, secim.HayvanId!.Value, secim.HizmetId!.Value, secim.Tarih!.Value, iptal, mevcut?.RandevuId)
                : [];
            return View("Al", new RandevuAramaSayfasi(secim, hayvanListesi, hizmetListesi, saatler, arandi, mevcut));
        }
    }
}
