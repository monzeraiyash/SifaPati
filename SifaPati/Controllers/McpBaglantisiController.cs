using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SifaPati.Data;
using SifaPati.Mcp;

namespace SifaPati.Controllers;

[Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class McpBaglantisiController(IOptionsMonitor<BearerTokenOptions> secenekler) : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AnahtarOlustur()
    {
        var ayarlar = secenekler.Get(McpErisimi.Sema);
        var bitis = DateTimeOffset.UtcNow + ayarlar.BearerTokenExpiration;
        var bilet = new AuthenticationTicket(User, new AuthenticationProperties { ExpiresUtc = bitis }, McpErisimi.Sema);
        return View(model: ayarlar.BearerTokenProtector.Protect(bilet));
    }
}
