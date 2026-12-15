using Microsoft.AspNetCore.Mvc;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    public abstract class RandevuKararlariController(RandevuService randevular, bool hekimOlarak) : Controller
    {
        protected RandevuService Randevular { get; } = randevular;

        [HttpGet]
        public abstract Task<IActionResult> Index(CancellationToken iptal);

        protected IActionResult GecersizSurum() =>
            BadRequest("Randevu sürümü geçersiz. Sayfayı yenileyip tekrar deneyin.");

        protected async Task<IActionResult> KarariKaydetAsync(int id, RandevuDurumu karar, int? surum, CancellationToken iptal)
        {
            if (surum is null or < 0) return GecersizSurum();
            var sonuc = await Randevular.KararVerAsync(User, hekimOlarak, id, karar, surum.Value, iptal);
            if (sonuc == RandevuIslemSonucu.Bulunamadi) return NotFound();
            if (sonuc == RandevuIslemSonucu.DurumUyusmazligi)
            {
                Response.StatusCode = StatusCodes.Status409Conflict;
                ViewData["Uyari"] = "Randevu değişti. Karar vermeden önce güncel kaydı kontrol edin.";
                return await Index(iptal);
            }
            TempData["Bildirim"] = karar == RandevuDurumu.Onaylandi ? "Randevu onaylandı." : "Randevu reddedildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
