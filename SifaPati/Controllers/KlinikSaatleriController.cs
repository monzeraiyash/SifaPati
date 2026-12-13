using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Models;

namespace SifaPati.Controllers;

public class KlinikSaatleriController(ApplicationDbContext veritabani) : Controller
{
    private const string DuzenlemeYolu = "[controller]/[action]/{id:int:range(0,6)}";

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken iptal) =>
        View(await veritabani.KlinikCalismaGunleri.AsNoTracking()
            .OrderBy(g => g.Gun == DayOfWeek.Sunday ? 7 : (int)g.Gun).ToListAsync(iptal));

    [Authorize(Roles = "Admin"), HttpGet(DuzenlemeYolu)]
    public async Task<IActionResult> Duzenle([FromRoute] int id, CancellationToken iptal)
    {
        var gun = await veritabani.KlinikCalismaGunleri.AsNoTracking().SingleOrDefaultAsync(g => (int)g.Gun == id, iptal);
        return gun == null ? NotFound() : View(gun);
    }

    [Authorize(Roles = "Admin"), HttpPost(DuzenlemeYolu), ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle([FromRoute] int id, [Bind("Acilis,Kapanis")] KlinikCalismaGunu form, CancellationToken iptal)
    {
        form.Gun = (DayOfWeek)id;
        if (!ModelState.IsValid) return View(form);
        var sayi = await veritabani.KlinikCalismaGunleri.Where(g => g.Gun == form.Gun)
            .ExecuteUpdateAsync(g => g.SetProperty(x => x.Acilis, form.Acilis).SetProperty(x => x.Kapanis, form.Kapanis), iptal);
        return sayi == 0 ? NotFound() : RedirectToAction(nameof(Index));
    }
}
