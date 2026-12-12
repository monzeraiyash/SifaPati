using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SifaPati.Data;

namespace SifaPati.Mcp;

public static class McpErisimi
{
    public const string Sema = "SifaPati.Mcp";

    public static async Task<bool> GuncelUyeMiAsync(AuthorizationHandlerContext baglam)
    {
        if (baglam.User.Identity?.IsAuthenticated != true || baglam.Resource is not HttpContext istek)
            return false;

        var oturum = istek.RequestServices.GetRequiredService<SignInManager<IdentityUser>>();
        var uye = await oturum.ValidateSecurityStampAsync(baglam.User);
        return uye != null && await oturum.UserManager.IsInRoleAsync(uye, UyeKullaniciYoneticisi.UyeRolu);
    }
}
