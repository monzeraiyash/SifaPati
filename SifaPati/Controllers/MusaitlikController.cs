using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Veterinerler/{veterinerId:int}/Musaitlik")]
    public class MusaitlikController(MusaitlikService servis) : Controller
    {
        [AllowAnonymous]
        [HttpGet("")]
        public Task<IActionResult> Index([FromRoute] int veterinerId, CancellationToken iptal)
            => SayfayiGosterAsync(veterinerId, null, null, iptal);

        [HttpGet("Duzenle/{aralikId:int}")]
        public Task<IActionResult> Duzenle([FromRoute] int veterinerId, [FromRoute] int aralikId, CancellationToken iptal)
            => SayfayiGosterAsync(veterinerId, aralikId, null, iptal);

        [HttpPost("Kaydet/{aralikId:int?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kaydet([FromRoute] int veterinerId, [FromRoute] int? aralikId,
            [Bind(Prefix = "Form")] MusaitlikFormu form, CancellationToken iptal)
        {
            if (ModelState.IsValid && form.Gun is DayOfWeek gun && form.Baslangic is TimeOnly baslangic && form.Bitis is TimeOnly bitis)
            {
                var sonuc = await servis.KaydetAsync(veterinerId, aralikId, gun, baslangic, bitis, iptal);
                if (!sonuc.Bulundu) return NotFound();
                if (sonuc.Hata == null) return RedirectToAction(nameof(Index), new { veterinerId });
                ModelState.AddModelError(string.Empty, sonuc.Hata);
            }
            return await SayfayiGosterAsync(veterinerId, aralikId, form, iptal);
        }

        [HttpPost("Sil/{aralikId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil([FromRoute] int veterinerId, [FromRoute] int aralikId, CancellationToken iptal)
        {
            if (!await servis.SilAsync(veterinerId, aralikId, iptal)) return NotFound();
            return RedirectToAction(nameof(Index), new { veterinerId });
        }

        private async Task<IActionResult> SayfayiGosterAsync(int veterinerId, int? aralikId, MusaitlikFormu? form, CancellationToken iptal)
        {
            var takvim = await servis.TakvimiGetirAsync(veterinerId, iptal);
            if (takvim == null) return NotFound();
            if (aralikId.HasValue)
            {
                var aralik = takvim.Araliklar.Find(a => a.VeterinerMusaitligiId == aralikId);
                if (aralik == null) return NotFound();
                form ??= new MusaitlikFormu { Gun = aralik.Gun, Baslangic = aralik.Baslangic, Bitis = aralik.Bitis };
            }
            return View("Index", new MusaitlikSayfasi(takvim, form ?? new MusaitlikFormu(), aralikId));
        }
    }
}
