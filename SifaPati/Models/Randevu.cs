using System.ComponentModel.DataAnnotations;

namespace SifaPati.Models
{
    public enum RandevuDurumu
    {
        Bekliyor,
        [Display(Name = "Onaylandı")] Onaylandi,
        Reddedildi,
        [Display(Name = "Tamamlandı")] Tamamlandi
    }

    public enum RandevuKararSonucu { Kaydedildi, Bulunamadi, DahaOnceKararVerildi }

    public class Randevu
    {
        public int RandevuId { get; set; }
        public int Surum { get; set; }
        public int EvcilHayvanId { get; set; }
        public EvcilHayvan EvcilHayvan { get; set; } = null!;
        public int VeterinerId { get; set; }
        public Veteriner Veteriner { get; set; } = null!;
        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; } = string.Empty;
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
        public DateOnly Tarih { get; set; }
        public TimeOnly Baslangic { get; set; }
        public TimeOnly Bitis { get; set; }
        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
        public string? MuayeneNotu { get; set; }
        public int MuayeneNotuSurumu { get; set; }
    }
}
