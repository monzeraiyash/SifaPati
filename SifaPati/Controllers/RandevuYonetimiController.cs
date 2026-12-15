using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Models;
using SifaPati.Services;

namespace SifaPati.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RandevuYonetimiController(RandevuService randevular) : RandevuKararlariController(randevular, hekimOlarak: false)
    {
        public override async Task<IActionResult> Index(CancellationToken iptal) =>
            View("Index", await Randevular.YonetimListesiAsync(User, hekimOlarak: false, iptal));

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Onayla([FromRoute] int id, [FromForm] int? surum, CancellationToken iptal) =>
            KarariKaydetAsync(id, RandevuDurumu.Onaylandi, surum, iptal);

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Reddet([FromRoute] int id, [FromForm] int? surum, CancellationToken iptal) =>
            KarariKaydetAsync(id, RandevuDurumu.Reddedildi, surum, iptal);

    }
}
