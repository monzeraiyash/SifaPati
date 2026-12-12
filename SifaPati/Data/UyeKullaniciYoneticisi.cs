using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace SifaPati.Data
{
    public class UyeKullaniciYoneticisi(
        IUserStore<IdentityUser> depo, IOptions<IdentityOptions> secenekler,
        IPasswordHasher<IdentityUser> parolaOzetleyici, IEnumerable<IUserValidator<IdentityUser>> kullaniciDogrulayicilari,
        IEnumerable<IPasswordValidator<IdentityUser>> parolaDogrulayicilari, ILookupNormalizer normalizasyon,
        IdentityErrorDescriber hatalar, IServiceProvider servisler, ILogger<UserManager<IdentityUser>> gunluk,
        ApplicationDbContext veritabani)
        : UserManager<IdentityUser>(depo, secenekler, parolaOzetleyici, kullaniciDogrulayicilari,
            parolaDogrulayicilari, normalizasyon, hatalar, servisler, gunluk)
    {
        public const string UyeRolu = "Üye";

        // Identity'nin parola ile üyelik kaydı ve rol ataması tek işlemde tamamlanır.
        public override async Task<IdentityResult> CreateAsync(IdentityUser kullanici, string parola)
        {
            await using var islem = await veritabani.Database.BeginTransactionAsync();
            var sonuc = await base.CreateAsync(kullanici, parola);
            if (!sonuc.Succeeded) return sonuc;

            sonuc = await AddToRoleAsync(kullanici, UyeRolu);
            if (sonuc.Succeeded) await islem.CommitAsync();
            return sonuc;
        }
    }
}
