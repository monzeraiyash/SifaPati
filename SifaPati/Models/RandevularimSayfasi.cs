namespace SifaPati.Models
{
    public record RandevularimSayfasi(IReadOnlyList<Randevu>? HekimRandevulari, IReadOnlyList<Randevu>? HayvanRandevulari);

    public enum RandevuTabloTuru { HayvanSahibi, Hekim, Yonetici }

    public record RandevuTablosu(IReadOnlyList<Randevu> Randevular, RandevuTabloTuru Tur = RandevuTabloTuru.HayvanSahibi);
}
