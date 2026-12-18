using System.Data;
using System.Globalization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Models;
using SifaPati.Models.Dto;

namespace SifaPati.Services
{
    public class RandevuService(ApplicationDbContext veritabani)
    {
        private IQueryable<Randevu> SahibinRandevusu(string sahipId, int id) =>
            veritabani.Randevular.Where(r => r.RandevuId == id && r.EvcilHayvan.SahipId == sahipId);

        public Task<Randevu?> SahibineGetirAsync(string sahipId, int id, CancellationToken iptal) =>
            SahibinRandevusu(sahipId, id).AsNoTracking().SingleOrDefaultAsync(iptal);

        public async Task<bool> SilAsync(string sahipId, int id, int surum, CancellationToken iptal) =>
            await SahibinRandevusu(sahipId, id).Where(r => r.Surum == surum && r.Durum != RandevuDurumu.Tamamlandi)
                .ExecuteDeleteAsync(iptal) == 1;

        public Task<List<Randevu>> ListeleAsync(string sahipId, CancellationToken iptal) =>
            veritabani.Randevular.AsNoTracking().Where(r => r.EvcilHayvan.SahipId == sahipId)
                .Include(r => r.EvcilHayvan).Include(r => r.Veteriner)
                .OrderByDescending(r => r.Tarih).ThenBy(r => r.Baslangic).ToListAsync(iptal);

        private IQueryable<Randevu> YonetilebilenRandevular(ClaimsPrincipal kullanici, bool hekimOlarak)
        {
            if (!hekimOlarak && kullanici.IsInRole("Admin")) return veritabani.Randevular;
            var hesapId = kullanici.FindFirstValue(ClaimTypes.NameIdentifier);
            if (hekimOlarak && kullanici.IsInRole("Veteriner") && hesapId != null)
                return veritabani.Randevular.Where(r => r.Veteriner.KullaniciId == hesapId);
            return veritabani.Randevular.Where(r => false);
        }

        public Task<List<Randevu>> YonetimListesiAsync(ClaimsPrincipal kullanici, bool hekimOlarak, CancellationToken iptal) =>
            YonetilebilenRandevular(kullanici, hekimOlarak).AsNoTracking().Include(r => r.EvcilHayvan).Include(r => r.Veteriner)
                .OrderByDescending(r => r.Durum == RandevuDurumu.Bekliyor)
                .ThenBy(r => r.Tarih).ThenBy(r => r.Baslangic).ThenBy(r => r.RandevuId).ToListAsync(iptal);

        public Task<RandevuIslemSonucu> KararVerAsync(ClaimsPrincipal kullanici, bool hekimOlarak, int id, RandevuDurumu karar,
            int surum, CancellationToken iptal)
        {
            if (karar is not (RandevuDurumu.Onaylandi or RandevuDurumu.Reddedildi))
                throw new ArgumentOutOfRangeException(nameof(karar));

            var randevu = YonetilebilenRandevular(kullanici, hekimOlarak).Where(r => r.RandevuId == id);
            return DurumuDegistirAsync(randevu, RandevuDurumu.Bekliyor, karar, surum, iptal);
        }

        private static async Task<RandevuIslemSonucu> DurumuDegistirAsync(IQueryable<Randevu> randevu,
            RandevuDurumu beklenen, RandevuDurumu yeniDurum, int surum, CancellationToken iptal)
        {
            // İki istek aynı sürümle geldiğinde yalnızca biri durumu değiştirebilir.
            var degisen = await randevu.Where(r => r.Durum == beklenen && r.Surum == surum)
                .ExecuteUpdateAsync(alanlar => alanlar.SetProperty(r => r.Durum, yeniDurum)
                    .SetProperty(r => r.Surum, r => r.Surum + 1), iptal);
            if (degisen == 1) return RandevuIslemSonucu.Kaydedildi;
            return await randevu.AnyAsync(iptal)
                ? RandevuIslemSonucu.DurumUyusmazligi
                : RandevuIslemSonucu.Bulunamadi;
        }

        private IQueryable<Randevu> HekiminRandevusu(ClaimsPrincipal kullanici, int id) =>
            YonetilebilenRandevular(kullanici, hekimOlarak: true).Where(r => r.RandevuId == id);

        public Task<Randevu?> HekiminRandevusunuGetirAsync(ClaimsPrincipal kullanici, int id, CancellationToken iptal) =>
            HekiminRandevusu(kullanici, id).AsNoTracking().Include(r => r.EvcilHayvan).SingleOrDefaultAsync(iptal);

        public Task<RandevuIslemSonucu> TamamlaAsync(ClaimsPrincipal kullanici, int id, int surum, CancellationToken iptal) =>
            DurumuDegistirAsync(HekiminRandevusu(kullanici, id), RandevuDurumu.Onaylandi,
                RandevuDurumu.Tamamlandi, surum, iptal);

        public async Task<bool> MuayeneNotunuKaydetAsync(ClaimsPrincipal kullanici, int id, string not, int surum, CancellationToken iptal)
        {
            if (string.IsNullOrWhiteSpace(not)) throw new ArgumentException("Muayene notunu girin.", nameof(not));
            var metin = not.Trim();
            return await HekiminRandevusu(kullanici, id)
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi && r.MuayeneNotuSurumu == surum)
                .ExecuteUpdateAsync(alanlar => alanlar.SetProperty(r => r.MuayeneNotu, metin)
                    .SetProperty(r => r.MuayeneNotuSurumu, r => r.MuayeneNotuSurumu + 1), iptal) == 1;
        }

        public async Task<List<UygunSaatAraligi>> UygunSaatleriGetirAsync(string sahipId, int hayvanId,
            int hizmetId, DateOnly tarih, CancellationToken iptal, int? duzenlenenId = null)
        {
            if (!await veritabani.EvcilHayvanlar.AnyAsync(h => h.EvcilHayvanId == hayvanId && h.SahipId == sahipId, iptal))
                return [];
            var sure = await veritabani.Hizmetler.Where(h => h.HizmetId == hizmetId)
                .Select(h => h.SureDakika).SingleOrDefaultAsync(iptal);
            return await SaatleriHesaplaAsync(hayvanId, hizmetId, null, tarih, sure, iptal, duzenlenenId);
        }

        public async Task<UygunSaatlerDto?> HizmetSaatleriniGetirAsync(int hizmetId, DateOnly tarih, CancellationToken iptal)
        {
            var hizmet = await veritabani.Hizmetler.Where(h => h.HizmetId == hizmetId)
                .Select(h => new { h.HizmetAdi, h.SureDakika }).SingleOrDefaultAsync(iptal);
            if (hizmet == null) return null;

            var araliklar = await SaatleriHesaplaAsync(null, hizmetId, null, tarih, hizmet.SureDakika, iptal);
            var saatler = araliklar.Select(a => new HekimSaatAraligiDto(a.VeterinerId, a.HekimAdi,
                a.IlkBaslangic.ToString("HH:mm", CultureInfo.InvariantCulture),
                a.SonBaslangic.ToString("HH:mm", CultureInfo.InvariantCulture))).ToList();
            return new UygunSaatlerDto(hizmetId, hizmet.HizmetAdi, hizmet.SureDakika, tarih, saatler);
        }

        private static int Dakika(TimeOnly saat) => saat.Hour * 60 + saat.Minute;

        private async Task<List<UygunSaatAraligi>> SaatleriHesaplaAsync(int? hayvanId, int hizmetId, int? veterinerId,
            DateOnly tarih, int sure, CancellationToken iptal, int? duzenlenenId = null)
        {
            var simdi = KlinikSaati.Simdi;
            var bugun = DateOnly.FromDateTime(simdi);
            if (tarih < bugun || sure < 1 || sure > Hizmet.EnUzunSureDakika) return [];
            var ilkDakika = tarih == bugun ? simdi.Hour * 60 + simdi.Minute + 1 : 0;

            var hekimler = veritabani.Veterinerler.Where(v => v.VeterinerHizmetleri.Any(h => h.HizmetId == hizmetId));
            if (veterinerId.HasValue) hekimler = hekimler.Where(v => v.VeterinerId == veterinerId.Value);
            var gun = tarih.DayOfWeek;
            var klinik = await veritabani.KlinikCalismaGunleri.AsNoTracking().SingleAsync(g => g.Gun == gun, iptal);
            if (klinik.Acilis is not TimeOnly acilis || klinik.Kapanis is not TimeOnly kapanis) return [];
            var vardiyalar = await hekimler.SelectMany(v => v.Musaitlikler.Where(m => m.Gun == gun)
                .Select(m => new { v.VeterinerId, v.AdSoyad, m.Baslangic, m.Bitis }))
                .OrderBy(m => m.AdSoyad).ThenBy(m => m.VeterinerId).ToListAsync(iptal);
            if (vardiyalar.Count == 0) return [];

            var hekimIdleri = vardiyalar.Select(v => v.VeterinerId).Distinct().ToArray();
            var doluSaatler = await veritabani.Randevular
                .Where(r => r.RandevuId != duzenlenenId && r.Tarih == tarih && r.Durum != RandevuDurumu.Reddedildi &&
                    (hekimIdleri.Contains(r.VeterinerId) || r.EvcilHayvanId == hayvanId))
                .Select(r => new { r.VeterinerId, r.EvcilHayvanId, r.Baslangic, r.Bitis }).ToListAsync(iptal);

            var sonuc = new List<UygunSaatAraligi>();
            foreach (var hekim in vardiyalar.GroupBy(v => new { v.VeterinerId, v.AdSoyad }))
            {
                // Her dakika için önce hekimin çalışma aralıklarını aç, sonra dolu dakikaları çıkar.
                var bos = new bool[24 * 60];
                foreach (var vardiya in hekim)
                {
                    var ilk = Math.Max(Dakika(acilis), Dakika(vardiya.Baslangic));
                    var son = Math.Min(Dakika(kapanis), Dakika(vardiya.Bitis));
                    if (ilk < son) Array.Fill(bos, true, ilk, son - ilk);
                }
                foreach (var dolu in doluSaatler.Where(r => r.VeterinerId == hekim.Key.VeterinerId || r.EvcilHayvanId == hayvanId))
                    Array.Fill(bos, false, Dakika(dolu.Baslangic), Dakika(dolu.Bitis) - Dakika(dolu.Baslangic));

                var dakika = ilkDakika;
                while (dakika < bos.Length)
                {
                    while (dakika < bos.Length && !bos[dakika]) dakika++;
                    var baslangic = dakika;
                    while (dakika < bos.Length && bos[dakika]) dakika++;
                    if (dakika - baslangic >= sure)
                        sonuc.Add(new UygunSaatAraligi(hekim.Key.VeterinerId, hekim.Key.AdSoyad,
                            TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(baslangic)),
                            TimeOnly.FromTimeSpan(TimeSpan.FromMinutes(dakika - sure))));
                }
            }
            return sonuc;
        }

        public async Task<string?> KaydetAsync(string sahipId, int hayvanId, int hizmetId, int veterinerId,
            DateOnly tarih, TimeOnly saat, int gosterilenSure, decimal gosterilenUcret, CancellationToken iptal,
            int? duzenlenenId = null, int surum = 0)
        {
            if (saat.Ticks % TimeSpan.TicksPerMinute != 0) return "Başlangıç saatini saat ve dakika olarak girin.";

            await using var islem = await veritabani.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, iptal);
            // Hekim ve hayvan için gelen rezervasyonlar son uygunluk kontrolünü sırayla yapar.
            var hekimVar = await veritabani.Veterinerler
                .FromSqlInterpolated($"SELECT * FROM [Veterinerler] WITH (UPDLOCK,HOLDLOCK) WHERE [VeterinerId] = {veterinerId}")
                .AnyAsync(iptal);
            if (!hekimVar) return "Seçilen veteriner hekim bulunamadı.";
            var hayvanVar = await veritabani.EvcilHayvanlar
                .FromSqlInterpolated($"SELECT * FROM [EvcilHayvanlar] WITH (UPDLOCK,HOLDLOCK) WHERE [EvcilHayvanId] = {hayvanId} AND [SahipId] = {sahipId}")
                .AnyAsync(iptal);
            if (!hayvanVar) return "Kendi evcil hayvanlarınızdan birini seçin.";

            Randevu randevu;
            if (duzenlenenId is int id)
            {
                var mevcut = await veritabani.Randevular
                    .FromSqlInterpolated($"SELECT * FROM [Randevular] WITH (UPDLOCK) WHERE [RandevuId] = {id}")
                    .Where(r => r.EvcilHayvan.SahipId == sahipId).SingleOrDefaultAsync(iptal);
                if (mevcut == null) return "Randevu bulunamadı.";
                if (mevcut.Durum == RandevuDurumu.Tamamlandi || mevcut.Surum != surum)
                    return "Randevu değişti. Güncel kaydı kontrol edin.";
                randevu = mevcut;
            }
            else
            {
                randevu = new Randevu();
            }

            var hizmet = await veritabani.VeterinerHizmetleri.Where(h => h.VeterinerId == veterinerId && h.HizmetId == hizmetId)
                .Select(h => h.Hizmet).AsNoTracking().SingleOrDefaultAsync(iptal);
            if (hizmet == null) return "Seçilen hekim bu hizmeti vermiyor.";
            if (hizmet.SureDakika != gosterilenSure || hizmet.Ucret != gosterilenUcret)
                return "Hizmetin süresi veya ücreti değişti. Güncel bilgileri kontrol edip yeniden saat seçin.";
            if (tarih.ToDateTime(saat) <= KlinikSaati.Simdi) return "Gelecekte bir randevu saati seçin.";

            var araliklar = await SaatleriHesaplaAsync(hayvanId, hizmetId, veterinerId, tarih, hizmet.SureDakika, iptal, duzenlenenId);
            if (!araliklar.Any(a => a.IlkBaslangic <= saat && saat <= a.SonBaslangic))
            {
                if (hizmet.SureDakika > Hizmet.EnUzunSureDakika - Dakika(saat))
                    return "Hizmet bu günün çalışma saatlerine sığmıyor.";
                var bitis = saat.AddMinutes(hizmet.SureDakika);
                var cakisanlar = veritabani.Randevular.Where(r => r.RandevuId != duzenlenenId && r.Tarih == tarih && r.Durum != RandevuDurumu.Reddedildi
                    && r.Baslangic < bitis && saat < r.Bitis);
                if (await cakisanlar.AnyAsync(r => r.EvcilHayvanId == hayvanId, iptal))
                    return "Hayvanınızın bu zaman aralığında başka bir randevusu var.";
                if (await cakisanlar.AnyAsync(r => r.VeterinerId == veterinerId, iptal))
                    return "Veteriner hekimin bu zaman aralığında başka bir randevusu var.";
                return "Hizmetin tamamı kliniğin çalışma saatlerine veya hekimin müsaitlik saatlerine sığmıyor.";
            }

            randevu.EvcilHayvanId = hayvanId;
            randevu.HizmetId = hizmetId;
            randevu.VeterinerId = veterinerId;
            randevu.Tarih = tarih;
            randevu.Baslangic = saat;
            randevu.Bitis = saat.AddMinutes(hizmet.SureDakika);
            randevu.HizmetAdi = hizmet.HizmetAdi;
            randevu.SureDakika = hizmet.SureDakika;
            randevu.Ucret = hizmet.Ucret;
            randevu.Durum = RandevuDurumu.Bekliyor;
            if (duzenlenenId.HasValue) randevu.Surum++;
            else veritabani.Randevular.Add(randevu);
            await veritabani.SaveChangesAsync(iptal);
            await islem.CommitAsync(iptal);
            return null;
        }
    }
}
