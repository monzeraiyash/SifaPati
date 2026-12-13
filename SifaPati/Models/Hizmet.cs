namespace SifaPati.Models
{
    public class Hizmet
    {
        // Randevu aynı gün içinde en geç 23.59'da bitmelidir.
        public const int EnUzunSureDakika = 24 * 60 - 1;

        public int HizmetId { get; set; }
        public string HizmetAdi { get; set; } = string.Empty;
        public int SureDakika { get; set; }
        public decimal Ucret { get; set; }
    }
}
