using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Models;

namespace SifaPati.Services
{
    public class VeterinerService(ApplicationDbContext veritabani, UserManager<IdentityUser> kullanicilar)
    {
        private static IQueryable<VeterinerOzeti> OzetleriSec(IQueryable<Veteriner> sorgu)
        {
            return sorgu.AsNoTracking().AsSplitQuery().Select(v => new VeterinerOzeti(v.VeterinerId, v.AdSoyad,
                v.VeterinerUzmanliklari.Select(bag => bag.UzmanlikAlani)
                    .OrderBy(alan => alan.UzmanlikAdi).ToList(),
                v.VeterinerHizmetleri.Select(bag => bag.Hizmet)
                    .OrderBy(h => h.HizmetAdi).ThenBy(h => h.HizmetId).ToList()));
        }

        public Task<List<VeterinerOzeti>> ListeleAsync(CancellationToken iptalBelirteci)
        {
            var sirali = veritabani.Veterinerler.OrderBy(v => v.AdSoyad).ThenBy(v => v.VeterinerId);
            return OzetleriSec(sirali).ToListAsync(iptalBelirteci);
        }

        public Task<List<UzmanlikAlani>> UzmanliklariListeleAsync(CancellationToken iptalBelirteci)
        {
            return veritabani.UzmanlikAlanlari.AsNoTracking().OrderBy(alan => alan.UzmanlikAdi)
                .ToListAsync(iptalBelirteci);
        }

        private async Task<string?> SecimleriDogrulaAsync(int[] uzmanliklar, int[] hizmetler, CancellationToken iptalBelirteci)
        {
            if (uzmanliklar.Length > 0 && uzmanliklar.Length != await veritabani.UzmanlikAlanlari
                    .CountAsync(alan => uzmanliklar.Contains(alan.UzmanlikAlaniId), iptalBelirteci))
                return "Seçtiğiniz uzmanlık alanı bulunamadı. Lütfen listeden tekrar seçin.";

            if (hizmetler.Length > 0 && hizmetler.Length != await veritabani.Hizmetler
                    .CountAsync(h => hizmetler.Contains(h.HizmetId), iptalBelirteci))
                return "Seçtiğiniz hizmet bulunamadı. Lütfen listeden tekrar seçin.";

            return null;
        }

        public async Task<string?> EkleAsync(string adSoyad, string eposta, int[] secilenUzmanliklar,
            int[] secilenHizmetler, CancellationToken iptalBelirteci)
        {
            var hesap = await kullanicilar.FindByEmailAsync(eposta.Trim());
            if (hesap == null)
                return "Bu e-posta adresiyle kayıtlı bir hesap bulunamadı.";

            const string kayitliHesap = "Bu hesap zaten bir veteriner hekime bağlı.";
            if (await veritabani.Veterinerler.AnyAsync(v => v.KullaniciId == hesap.Id, iptalBelirteci))
                return kayitliHesap;

            await using var islem = await veritabani.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, iptalBelirteci);
            var uzmanliklar = secilenUzmanliklar.Distinct().ToArray();
            var hizmetler = secilenHizmetler.Distinct().ToArray();
            var hataMesaji = await SecimleriDogrulaAsync(uzmanliklar, hizmetler, iptalBelirteci);
            if (hataMesaji != null) return hataMesaji;

            var veteriner = new Veteriner { AdSoyad = adSoyad.Trim(), KullaniciId = hesap.Id };
            foreach (var alanId in uzmanliklar)
                veteriner.VeterinerUzmanliklari.Add(new VeterinerUzmanlikAlani { UzmanlikAlaniId = alanId });
            foreach (var hizmetId in hizmetler)
                veteriner.VeterinerHizmetleri.Add(new VeterinerHizmet { HizmetId = hizmetId });
            veritabani.Veterinerler.Add(veteriner);
            try
            {
                await veritabani.SaveChangesAsync(iptalBelirteci);
            }
            catch (DbUpdateException hata) when (hata.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return kayitliHesap;
            }
            catch (DbUpdateException hata) when (hata.InnerException is SqlException { Number: 547 })
            {
                return "Seçilen kullanıcı hesabı artık mevcut değil.";
            }

            if (!await kullanicilar.IsInRoleAsync(hesap, "Veteriner"))
            {
                var sonuc = await kullanicilar.AddToRoleAsync(hesap, "Veteriner");
                if (!sonuc.Succeeded)
                    return "Veteriner rolü atanamadı. Hesabı kontrol edip tekrar deneyin.";
            }

            await islem.CommitAsync(iptalBelirteci);
            return null;
        }

        public Task<VeterinerOzeti?> GetirAsync(int id, CancellationToken iptalBelirteci)
        {
            return OzetleriSec(veritabani.Veterinerler.Where(v => v.VeterinerId == id))
                .SingleOrDefaultAsync(iptalBelirteci);
        }

        public async Task<(bool Bulundu, string? Hata)> GuncelleAsync(int id, string adSoyad, int[] secilenUzmanliklar,
            int[] secilenHizmetler, CancellationToken iptalBelirteci)
        {
            await using var islem = await veritabani.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, iptalBelirteci);
            var yeniAd = adSoyad.Trim();
            var sayi = await veritabani.Veterinerler.Where(v => v.VeterinerId == id)
                .ExecuteUpdateAsync(alanlar => alanlar.SetProperty(v => v.AdSoyad, yeniAd), iptalBelirteci);
            if (sayi == 0) return (false, null);

            var secim = secilenUzmanliklar.Distinct().ToArray();
            var hizmetler = secilenHizmetler.Distinct().ToArray();
            var hataMesaji = await SecimleriDogrulaAsync(secim, hizmetler, iptalBelirteci);
            if (hataMesaji != null) return (true, hataMesaji);

            var baglar = veritabani.VeterinerUzmanlikAlanlari.Where(bag => bag.VeterinerId == id);
            var mevcut = await baglar.Select(bag => bag.UzmanlikAlaniId).ToListAsync(iptalBelirteci);
            var kaldirilan = mevcut.Except(secim).ToArray();
            if (kaldirilan.Length > 0)
                await baglar.Where(bag => kaldirilan.Contains(bag.UzmanlikAlaniId)).ExecuteDeleteAsync(iptalBelirteci);
            foreach (var alanId in secim.Except(mevcut))
                veritabani.VeterinerUzmanlikAlanlari.Add(new VeterinerUzmanlikAlani { VeterinerId = id, UzmanlikAlaniId = alanId });

            var mevcutHizmetler = await veritabani.VeterinerHizmetleri.Where(bag => bag.VeterinerId == id)
                .ToListAsync(iptalBelirteci);
            veritabani.VeterinerHizmetleri.RemoveRange(mevcutHizmetler.Where(bag => !hizmetler.Contains(bag.HizmetId)));
            foreach (var hizmetId in hizmetler.Except(mevcutHizmetler.Select(bag => bag.HizmetId)))
                veritabani.VeterinerHizmetleri.Add(new VeterinerHizmet { VeterinerId = id, HizmetId = hizmetId });

            await veritabani.SaveChangesAsync(iptalBelirteci);
            await islem.CommitAsync(iptalBelirteci);
            return (true, null);
        }

        public async Task<IdentityResult?> SilAsync(int id, CancellationToken iptalBelirteci)
        {
            await using var islem = await veritabani.Database.BeginTransactionAsync(iptalBelirteci);
            var kayit = veritabani.Veterinerler.Where(v => v.VeterinerId == id);
            var hesapId = await kayit.Select(v => v.KullaniciId).SingleOrDefaultAsync(iptalBelirteci);
            if (hesapId == null || await kayit.ExecuteDeleteAsync(iptalBelirteci) == 0)
                return null;

            var hesap = await kullanicilar.FindByIdAsync(hesapId);
            if (hesap != null && await kullanicilar.IsInRoleAsync(hesap, "Veteriner"))
            {
                var sonuc = await kullanicilar.RemoveFromRoleAsync(hesap, "Veteriner");
                if (!sonuc.Succeeded) return sonuc;
            }

            await islem.CommitAsync(iptalBelirteci);
            return IdentityResult.Success;
        }
    }
}
