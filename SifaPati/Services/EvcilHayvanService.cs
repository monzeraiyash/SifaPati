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

        public async Task<bool> GuncelleAsync(string sahipId, int id, EvcilHayvanFormu form, CancellationToken iptal)
        {
            var bilgiler = FormuOku(form);
            return await SahibinHayvanlari(sahipId).Where(h => h.EvcilHayvanId == id)
                .ExecuteUpdateAsync(alanlar => alanlar
                    .SetProperty(h => h.Ad, bilgiler.Ad)
                    .SetProperty(h => h.Tur, bilgiler.Tur)
                    .SetProperty(h => h.Irk, bilgiler.Irk)
                    .SetProperty(h => h.DogumTarihi, bilgiler.DogumTarihi)
                    .SetProperty(h => h.Kilo, bilgiler.Kilo), iptal) == 1;
        }

        public async Task<bool> SilAsync(string sahipId, int id, CancellationToken iptal)
            => await SahibinHayvanlari(sahipId).Where(h => h.EvcilHayvanId == id).ExecuteDeleteAsync(iptal) == 1;
    }
}
