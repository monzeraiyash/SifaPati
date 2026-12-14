using System.Data;
using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Models;
using SifaPati.Models.Dto;

namespace SifaPati.Services
{
    public class AsiKaydiService(ApplicationDbContext veritabani)
    {
        private IQueryable<EvcilHayvan> SahibinHayvani(string sahipId, int hayvanId) =>
            veritabani.EvcilHayvanlar.Where(h => h.SahipId == sahipId && h.EvcilHayvanId == hayvanId);

        public Task<EvcilHayvan?> DefteriGetirAsync(string sahipId, int hayvanId, CancellationToken iptal) =>
            SahibinHayvani(sahipId, hayvanId).AsNoTracking()
                .Include(h => h.AsiKayitlari.OrderByDescending(a => a.YapildigiTarih).ThenByDescending(a => a.AsiKaydiId))
                .SingleOrDefaultAsync(iptal);

        public async Task<AsiTakvimiDto?> TakvimiGetirAsync(string sahipId, int hayvanId, CancellationToken iptal)
        {
            var hayvan = await SahibinHayvani(sahipId, hayvanId).AsNoTracking()
                .Select(h => new
                {
                    h.EvcilHayvanId, h.Ad,
                    Gecmis = h.AsiKayitlari
                        .OrderByDescending(a => a.YapildigiTarih).ThenByDescending(a => a.AsiKaydiId)
                        .Select(a => new AsiKaydiDto(a.AsiKaydiId, a.AsiAdi, a.YapildigiTarih, a.SonrakiDozTarihi))
                        .ToList()
                })
                .SingleOrDefaultAsync(iptal);
            if (hayvan == null) return null;

            var bugun = KlinikSaati.Bugun;
            var yaklasanDozlar = hayvan.Gecmis
                .Where(a => a.SonrakiDozTarihi >= bugun)
                .OrderBy(a => a.SonrakiDozTarihi).ThenBy(a => a.AsiKaydiId)
                .Select(a => new YaklasanDozDto(a.AsiAdi, a.SonrakiDozTarihi))
                .ToList();
            return new AsiTakvimiDto(hayvan.EvcilHayvanId, hayvan.Ad, hayvan.Gecmis, yaklasanDozlar);
        }

        public async Task<(bool Bulundu, string? Hata)> KaydetAsync(string sahipId, int hayvanId, int? kayitId,
            string asiAdi, DateOnly yapildigiTarih, DateOnly sonrakiDozTarihi, CancellationToken iptal)
        {
            if (string.IsNullOrWhiteSpace(asiAdi)) return (true, "Aşı adını girin.");
            if (yapildigiTarih > KlinikSaati.Bugun)
                return (true, "Aşının yapıldığı tarih gelecekte olamaz.");
            if (sonrakiDozTarihi <= yapildigiTarih)
                return (true, "Sonraki doz tarihi aşının yapıldığı tarihten sonra olmalıdır.");

            var ad = asiAdi.Trim();
            // Kayıt tamamlanana kadar doğum tarihi başka bir işlemde değişmemeli.
            await using var islem = await veritabani.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, iptal);
            var hayvan = SahibinHayvani(sahipId, hayvanId);
            var dogumTarihi = await hayvan.Select(h => (DateOnly?)h.DogumTarihi).SingleOrDefaultAsync(iptal);
            if (dogumTarihi == null) return (false, null);
            if (yapildigiTarih < dogumTarihi) return (true, AsiKaydiFormu.DogumTarihiHatasi);

            if (kayitId.HasValue)
            {
                var satir = await hayvan.SelectMany(h => h.AsiKayitlari).Where(a => a.AsiKaydiId == kayitId.Value)
                    .ExecuteUpdateAsync(alanlar => alanlar.SetProperty(a => a.AsiAdi, ad)
                        .SetProperty(a => a.YapildigiTarih, yapildigiTarih)
                        .SetProperty(a => a.SonrakiDozTarihi, sonrakiDozTarihi), iptal);
                if (satir == 0) return (false, null);
            }
            else
            {
                veritabani.AsiKayitlari.Add(new AsiKaydi
                {
                    EvcilHayvanId = hayvanId, AsiAdi = ad, YapildigiTarih = yapildigiTarih, SonrakiDozTarihi = sonrakiDozTarihi
                });
                await veritabani.SaveChangesAsync(iptal);
            }
            await islem.CommitAsync(iptal);
            return (true, null);
        }

        public async Task<bool> SilAsync(string sahipId, int hayvanId, int kayitId, CancellationToken iptal) =>
            await SahibinHayvani(sahipId, hayvanId).SelectMany(h => h.AsiKayitlari)
                .Where(a => a.AsiKaydiId == kayitId).ExecuteDeleteAsync(iptal) == 1;
    }
}
