using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SifaPati.Data;
using SifaPati.Models.Dto;
using SifaPati.Services;

namespace SifaPati.Controllers.Api;

[ApiController]
[Authorize(Roles = UyeKullaniciYoneticisi.UyeRolu)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
[Route("api/hayvanlar/{hayvanId}/asi-takvimi")]
public class AsiTakvimiController(AsiKaydiService asilar, UserManager<IdentityUser> kullanicilar) : ControllerBase
{
    [HttpGet(Name = "HayvanAsiTakvimi")]
    public async Task<ActionResult<AsiTakvimiDto>> Getir(
        [FromRoute, Range(1, int.MaxValue, ErrorMessage = "Geçerli bir hayvan numarası girin.")] int hayvanId,
        CancellationToken iptal)
    {
        var sahipId = kullanicilar.GetUserId(User);
        if (sahipId == null) return Unauthorized();

        var takvim = await asilar.TakvimiGetirAsync(sahipId, hayvanId, iptal);
        if (takvim == null)
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Hesabınızda bu hayvan bulunamadı.");
        return Ok(takvim);
    }
}
