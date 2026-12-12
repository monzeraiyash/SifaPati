using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SifaPati.Areas.Identity;

public sealed class DogrulamaOturumu(SignInManager<IdentityUser> oturum) : IAsyncPageFilter
{
    public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context) => Task.CompletedTask;

    public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
    {
        // İlk kurulum anahtarı oluşturulduğunda veya doğrulama ayarı değiştiğinde
        // Identity aynı kullanıcı kaydının güvenlik damgasını yeniler.
        var kullanici = await oturum.UserManager.GetUserAsync(context.HttpContext.User);
        var oncekiDamga = kullanici?.SecurityStamp;
        var sonuc = await next();

        if (sonuc.Exception == null && kullanici != null && kullanici.SecurityStamp != oncekiDamga)
            await oturum.RefreshSignInAsync(kullanici);
    }
}
