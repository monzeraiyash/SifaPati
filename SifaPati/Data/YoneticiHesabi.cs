using Microsoft.AspNetCore.Identity;

namespace SifaPati.Data
{
    public static class YoneticiHesabi
    {
        public static async Task OlusturAsync(IServiceProvider servisler, string eposta, string parola)
        {
            var veritabani = servisler.GetRequiredService<ApplicationDbContext>();
            var roller = servisler.GetRequiredService<RoleManager<IdentityRole>>();
            var kullanicilar = servisler.GetRequiredService<UserManager<IdentityUser>>();
            await using var islem = await veritabani.Database.BeginTransactionAsync();

            var mevcut = await kullanicilar.FindByEmailAsync(eposta);
            if (mevcut != null)
            {
                if (!await kullanicilar.IsInRoleAsync(mevcut, "Admin"))
                    throw new InvalidOperationException("Bu e-posta başka bir hesaba ait.");
                return;
            }

            if (!await roller.RoleExistsAsync("Admin"))
                SonucuKontrolEt(await roller.CreateAsync(new IdentityRole("Admin")));

            var yonetici = new IdentityUser { UserName = eposta, Email = eposta, EmailConfirmed = true };
            // Ödevde verilen yerel yönetici parolası yalnızca bu hesap için kullanılır.
            yonetici.PasswordHash = kullanicilar.PasswordHasher.HashPassword(yonetici, parola);
            SonucuKontrolEt(await kullanicilar.CreateAsync(yonetici));
            SonucuKontrolEt(await kullanicilar.AddToRoleAsync(yonetici, "Admin"));
            await islem.CommitAsync();
        }

        private static void SonucuKontrolEt(IdentityResult sonuc)
        {
            if (!sonuc.Succeeded)
                throw new InvalidOperationException(string.Join(", ", sonuc.Errors.Select(hata => hata.Code)));
        }
    }
}
