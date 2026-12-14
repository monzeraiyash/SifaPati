using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Models;

namespace SifaPati.Services
{
    public class EvcilHayvanService(ApplicationDbContext veritabani)
    {
        private IQueryable<EvcilHayvan> SahibinHayvanlari(string sahipId)
            => veritabani.EvcilHayvanlar.Where(h => h.SahipId == sahipId);

        public Task<List<EvcilHayvan>> ListeleAsync(string sahipId, CancellationToken iptal)
            => SahibinHayvanlari(sahipId).AsNoTracking().OrderBy(h => h.Ad).ThenBy(h => h.EvcilHayvanId)
                .ToListAsync(iptal);

        public Task<EvcilHayvan?> GetirAsync(string sahipId, int id, CancellationToken iptal)
            => SahibinHayvanlari(sahipId).AsNoTracking().SingleOrDefaultAsync(h => h.EvcilHayvanId == id, iptal);

        public async Task<EvcilHayvanFormu?> DuzenlemeFormunuGetirAsync(string sahipId, int id, CancellationToken iptal)
        {
            var hayvan = await SahibinHayvanlari(sahipId).Where(h => h.EvcilHayvanId == id)
                .Select(h => new
                {
                    h.Ad, h.Tur, h.Irk, h.DogumTarihi, h.Kilo,
                    IlkAsiTarihi = h.AsiKayitlari.Min(a => (DateOnly?)a.YapildigiTarih)
                }).SingleOrDefaultAsync(iptal);
            if (hayvan == null) return null;
            return new EvcilHayvanFormu
            {
                Ad = hayvan.Ad, Tur = hayvan.Tur, Irk = hayvan.Irk,
                DogumTarihi = hayvan.DogumTarihi, IlkAsiTarihi = hayvan.IlkAsiTarihi,
                Kilo = hayvan.Kilo.ToString("0.###", CultureInfo.GetCultureInfo("tr-TR"))
            };
        }

        public Task<List<int>> AdaGoreNumaralariGetirAsync(string sahipId, string ad, int? hayvanId, CancellationToken iptal)
        {
            var eslesenler = SahibinHayvanlari(sahipId).Where(h => h.Ad == ad);
            if (hayvanId.HasValue) eslesenler = eslesenler.Where(h => h.EvcilHayvanId == hayvanId.Value);
            return eslesenler.OrderBy(h => h.EvcilHayvanId).Select(h => h.EvcilHayvanId).ToListAsync(iptal);
        }

        private static EvcilHayvan FormuOku(EvcilHayvanFormu form) => new()
        {
            Ad = form.Ad.Trim(),
            Tur = form.Tur.Trim(),
            Irk = form.Irk.Trim(),
            DogumTarihi = form.DogumTarihi!.Value,
            Kilo = form.KiloyuOku()
        };

        public async Task EkleAsync(string sahipId, EvcilHayvanFormu form, CancellationToken iptal)
        {
            var hayvan = FormuOku(form);
            hayvan.SahipId = sahipId;
            veritabani.EvcilHayvanlar.Add(hayvan);
            await veritabani.SaveChangesAsync(iptal);
        }

        public async Task<(bool Bulundu, string? Hata)> GuncelleAsync(string sahipId, int id, EvcilHayvanFormu form, CancellationToken iptal)
        {
            var bilgiler = FormuOku(form);
            // Aşı kaydıyla eşzamanlı değişikliklerde hayvan satırını denetim bitene kadar kilitli tut.
            await using var islem = await veritabani.Database.BeginTransactionAsync(iptal);
            var sayi = await SahibinHayvanlari(sahipId).Where(h => h.EvcilHayvanId == id)
                .ExecuteUpdateAsync(alanlar => alanlar
                    .SetProperty(h => h.Ad, bilgiler.Ad)
                    .SetProperty(h => h.Tur, bilgiler.Tur)
                    .SetProperty(h => h.Irk, bilgiler.Irk)
                    .SetProperty(h => h.DogumTarihi, bilgiler.DogumTarihi)
                    .SetProperty(h => h.Kilo, bilgiler.Kilo), iptal);
            if (sayi == 0) return (false, null);

            if (await veritabani.AsiKayitlari.AnyAsync(a => a.EvcilHayvanId == id && a.YapildigiTarih < bilgiler.DogumTarihi, iptal))
                return (true, EvcilHayvanFormu.IlkAsiHatasi);

            await islem.CommitAsync(iptal);
            return (true, null);
        }

        public async Task<bool> SilAsync(string sahipId, int id, CancellationToken iptal)
            => await SahibinHayvanlari(sahipId).Where(h => h.EvcilHayvanId == id).ExecuteDeleteAsync(iptal) == 1;
    }
}
