using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SifaPati.Models;

namespace SifaPati.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
        public DbSet<KlinikCalismaGunu> KlinikCalismaGunleri => Set<KlinikCalismaGunu>();
        public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
        public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
        public DbSet<Randevu> Randevular => Set<Randevu>();
        public DbSet<Veteriner> Veterinerler => Set<Veteriner>();
        public DbSet<VeterinerHizmet> VeterinerHizmetleri => Set<VeterinerHizmet>();
        public DbSet<VeterinerMusaitligi> VeterinerMusaitlikleri => Set<VeterinerMusaitligi>();
        public DbSet<UzmanlikAlani> UzmanlikAlanlari => Set<UzmanlikAlani>();
        public DbSet<VeterinerUzmanlikAlani> VeterinerUzmanlikAlanlari => Set<VeterinerUzmanlikAlani>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<KlinikCalismaGunu>(g =>
            {
                g.Property(x => x.Gun).ValueGeneratedNever();
                g.Property(x => x.Acilis).HasPrecision(0);
                g.Property(x => x.Kapanis).HasPrecision(0);
                g.ToTable(t => t.HasCheckConstraint("CK_KlinikCalismaGunleri_Saat",
                    "[Gun] BETWEEN 0 AND 6 AND (([Acilis] IS NULL AND [Kapanis] IS NULL) OR " +
                    "([Acilis] IS NOT NULL AND [Kapanis] IS NOT NULL AND [Acilis] < [Kapanis]))"));
            });
            modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = "rol-veteriner",
                Name = "Veteriner",
                NormalizedName = "VETERINER",
                ConcurrencyStamp = "23a5e78c-abad-48ac-8795-95c04a301b63"
            });
            modelBuilder.Entity<Hizmet>().Property(h => h.Ucret).HasPrecision(18, 2);
            modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = "rol-uye",
                Name = UyeKullaniciYoneticisi.UyeRolu,
                NormalizedName = "ÜYE",
                ConcurrencyStamp = "e3139c99-e2ed-415e-abee-d4b66fae1bfe"
            });

            modelBuilder.Entity<EvcilHayvan>(hayvan =>
            {
                hayvan.HasOne<IdentityUser>().WithMany().HasForeignKey(h => h.SahipId)
                    .OnDelete(DeleteBehavior.Cascade);
                hayvan.Property(h => h.Kilo).HasPrecision(10, 3);
                hayvan.ToTable(t => t.HasCheckConstraint("CK_EvcilHayvanlar_Kilo", "[Kilo] > 0"));
            });

            modelBuilder.Entity<Randevu>(r =>
            {
                r.HasOne(x => x.EvcilHayvan).WithMany().HasForeignKey(x => x.EvcilHayvanId).OnDelete(DeleteBehavior.Restrict);
                r.HasOne(x => x.Veteriner).WithMany().HasForeignKey(x => x.VeterinerId).OnDelete(DeleteBehavior.Restrict);
                r.HasOne<Hizmet>().WithMany().HasForeignKey(x => x.HizmetId).OnDelete(DeleteBehavior.Restrict);
                r.Property(x => x.Ucret).HasPrecision(18, 2);
                r.Property(x => x.Baslangic).HasPrecision(0);
                r.Property(x => x.Bitis).HasPrecision(0);
                r.HasIndex(x => new { x.VeterinerId, x.Tarih, x.Baslangic });
                r.HasIndex(x => new { x.EvcilHayvanId, x.Tarih, x.Baslangic });
                r.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Randevular_Saat",
                        "[Baslangic] < [Bitis] AND DATEDIFF(MINUTE, [Baslangic], [Bitis]) = [SureDakika]");
                    t.HasCheckConstraint("CK_Randevular_MuayeneNotu",
                        $"[MuayeneNotu] IS NULL OR [Durum] = {(int)RandevuDurumu.Tamamlandi}");
                });
            });

            modelBuilder.Entity<AsiKaydi>(kayit =>
            {
                kayit.HasOne<EvcilHayvan>().WithMany(h => h.AsiKayitlari)
                    .HasForeignKey(a => a.EvcilHayvanId).OnDelete(DeleteBehavior.Cascade);
                kayit.ToTable(t => t.HasCheckConstraint("CK_AsiKayitlari_SonrakiDoz",
                    "[SonrakiDozTarihi] > [YapildigiTarih]"));
            });

            modelBuilder.Entity<Veteriner>()
                .HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<Veteriner>(veteriner => veteriner.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VeterinerMusaitligi>(aralik =>
            {
                aralik.HasOne<Veteriner>().WithMany(v => v.Musaitlikler)
                    .HasForeignKey(a => a.VeterinerId).OnDelete(DeleteBehavior.Cascade);
                aralik.HasIndex(a => new { a.VeterinerId, a.Gun, a.Baslangic }).IsUnique();
                aralik.Property(a => a.Baslangic).HasPrecision(0);
                aralik.Property(a => a.Bitis).HasPrecision(0);
                aralik.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_VeterinerMusaitlikleri_Gun", "[Gun] BETWEEN 0 AND 6");
                    t.HasCheckConstraint("CK_VeterinerMusaitlikleri_Saat", "[Baslangic] < [Bitis]");
                });
            });

            modelBuilder.Entity<VeterinerHizmet>(bag =>
            {
                bag.HasKey(h => new { h.VeterinerId, h.HizmetId });
                bag.HasOne<Veteriner>().WithMany(v => v.VeterinerHizmetleri)
                    .HasForeignKey(h => h.VeterinerId).OnDelete(DeleteBehavior.Cascade);
                bag.HasOne(h => h.Hizmet).WithMany()
                    .HasForeignKey(h => h.HizmetId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UzmanlikAlani>().HasData(
                new UzmanlikAlani { UzmanlikAlaniId = 1, UzmanlikAdi = "Küçük Hayvan" },
                new UzmanlikAlani { UzmanlikAlaniId = 2, UzmanlikAdi = "Egzotik Hayvan" },
                new UzmanlikAlani { UzmanlikAlaniId = 3, UzmanlikAdi = "Cerrahi" },
                new UzmanlikAlani { UzmanlikAlaniId = 4, UzmanlikAdi = "Dermatoloji" });

            modelBuilder.Entity<VeterinerUzmanlikAlani>(bag =>
            {
                bag.HasKey(u => new { u.VeterinerId, u.UzmanlikAlaniId });
                bag.HasOne<Veteriner>().WithMany(v => v.VeterinerUzmanliklari)
                    .HasForeignKey(u => u.VeterinerId).OnDelete(DeleteBehavior.Cascade);
                bag.HasOne(u => u.UzmanlikAlani).WithMany()
                    .HasForeignKey(u => u.UzmanlikAlaniId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
