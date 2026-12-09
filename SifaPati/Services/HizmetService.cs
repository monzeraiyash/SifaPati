using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Models;

namespace SifaPati.Services
{
    public class HizmetService(ApplicationDbContext veritabani)
    {
        public Task<List<Hizmet>> ListeleAsync(CancellationToken iptalBelirteci)
        {
            return veritabani.Hizmetler
                .AsNoTracking()
                .OrderBy(hizmet => hizmet.HizmetAdi)
                .ThenBy(hizmet => hizmet.HizmetId)
                .ToListAsync(iptalBelirteci);
        }

        public async Task EkleAsync(string hizmetAdi, int sureDakika, decimal ucret, CancellationToken iptalBelirteci)
        {
            var hizmet = new Hizmet
            {
                HizmetAdi = hizmetAdi.Trim(),
                SureDakika = sureDakika,
                Ucret = ucret
            };

            veritabani.Hizmetler.Add(hizmet);
            await veritabani.SaveChangesAsync(iptalBelirteci);
        }

        public Task<Hizmet?> GetirAsync(int id, CancellationToken iptalBelirteci)
        {
            return veritabani.Hizmetler.AsNoTracking()
                .SingleOrDefaultAsync(hizmet => hizmet.HizmetId == id, iptalBelirteci);
        }

        public async Task<bool> GuncelleAsync(int id, string hizmetAdi, int sureDakika, decimal ucret, CancellationToken iptalBelirteci)
        {
            var ad = hizmetAdi.Trim();
            var satirSayisi = await veritabani.Hizmetler.Where(hizmet => hizmet.HizmetId == id)
                .ExecuteUpdateAsync(alanlar => alanlar
                    .SetProperty(hizmet => hizmet.HizmetAdi, ad)
                    .SetProperty(hizmet => hizmet.SureDakika, sureDakika)
                    .SetProperty(hizmet => hizmet.Ucret, ucret), iptalBelirteci);
            return satirSayisi == 1;
        }

        public async Task<bool> SilAsync(int id, CancellationToken iptalBelirteci)
        {
            var satirSayisi = await veritabani.Hizmetler.Where(hizmet => hizmet.HizmetId == id)
                .ExecuteDeleteAsync(iptalBelirteci);
            return satirSayisi == 1;
        }
    }
}
