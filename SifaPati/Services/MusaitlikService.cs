using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Models;

namespace SifaPati.Services
{
    public class MusaitlikService(ApplicationDbContext veritabani)
    {
        public Task<VeterinerTakvimi?> TakvimiGetirAsync(int veterinerId, CancellationToken iptal)
        {
            return veritabani.Veterinerler.AsNoTracking()
                .Where(v => v.VeterinerId == veterinerId)
                .Select(v => new VeterinerTakvimi(v.VeterinerId, v.AdSoyad, v.Musaitlikler
                    .OrderBy(a => a.Gun == DayOfWeek.Sunday ? 7 : (int)a.Gun)
                    .ThenBy(a => a.Baslangic).ToList()))
                .SingleOrDefaultAsync(iptal);
        }

        public async Task<(bool Bulundu, string? Hata)> KaydetAsync(int veterinerId, int? aralikId,
            DayOfWeek gun, TimeOnly baslangic, TimeOnly bitis, CancellationToken iptal)
        {
            if (!Enum.IsDefined(gun))
                return (true, "Haftanın gününü seçin.");
            if (baslangic.Ticks % TimeSpan.TicksPerMinute != 0 || bitis.Ticks % TimeSpan.TicksPerMinute != 0)
                return (true, "Saatleri saat ve dakika olarak girin.");
            if (baslangic >= bitis)
                return (true, "Bitiş saati başlangıç saatinden sonra olmalıdır.");

            await using var islem = await veritabani.Database.BeginTransactionAsync(iptal);
            // Aynı hekime eşzamanlı yazan iki isteğin çakışma denetimini sırayla yapmasını sağlar.
            var hekimVar = await veritabani.Veterinerler
                .FromSqlInterpolated($"SELECT * FROM [Veterinerler] WITH (UPDLOCK, HOLDLOCK) WHERE [VeterinerId] = {veterinerId}")
                .AnyAsync(iptal);
            if (!hekimVar) return (false, null);

            var araliklar = veritabani.VeterinerMusaitlikleri.Where(a => a.VeterinerId == veterinerId);
            var ayniGun = araliklar.Where(a => a.Gun == gun);
            if (aralikId.HasValue)
                ayniGun = ayniGun.Where(a => a.VeterinerMusaitligiId != aralikId.Value);

            if (await ayniGun.AnyAsync(a => a.Baslangic < bitis && baslangic < a.Bitis, iptal))
                return (true, "Bu saatler hekimin aynı günkü başka bir müsaitlik aralığıyla çakışıyor.");

            if (aralikId.HasValue)
            {
                var satir = await araliklar.Where(a => a.VeterinerMusaitligiId == aralikId.Value)
                    .ExecuteUpdateAsync(alanlar => alanlar.SetProperty(a => a.Gun, gun)
                        .SetProperty(a => a.Baslangic, baslangic).SetProperty(a => a.Bitis, bitis), iptal);
                if (satir == 0) return (false, null);
            }
            else
            {
                veritabani.VeterinerMusaitlikleri.Add(new VeterinerMusaitligi
                {
                    VeterinerId = veterinerId, Gun = gun, Baslangic = baslangic, Bitis = bitis
                });
                await veritabani.SaveChangesAsync(iptal);
            }

            await islem.CommitAsync(iptal);
            return (true, null);
        }

        public async Task<bool> SilAsync(int veterinerId, int aralikId, CancellationToken iptal)
        {
            return await veritabani.VeterinerMusaitlikleri
                .Where(a => a.VeterinerId == veterinerId && a.VeterinerMusaitligiId == aralikId)
                .ExecuteDeleteAsync(iptal) == 1;
        }
    }
}
