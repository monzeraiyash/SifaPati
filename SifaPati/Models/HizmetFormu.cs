using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace SifaPati.Models
{
    public class HizmetFormu
    {
        [Display(Name = "Hizmet adı")]
        [Required(ErrorMessage = "Hizmet adını girin.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Hizmet adını girin.")]
        public string HizmetAdi { get; set; } = string.Empty;

        [Display(Name = "Süre (dakika)")]
        [Required(ErrorMessage = "Hizmet süresini girin.")]
        [Range(1, Hizmet.EnUzunSureDakika, ErrorMessage = "Süre {1} ile {2} dakika arasında olmalıdır.")]
        public int? SureDakika { get; set; }

        [Display(Name = "Ücret")]
        [Required(ErrorMessage = "Hizmet ücretini girin.")]
        [RegularExpression(@"[0-9]{1,16}([,.][0-9]{1,2})?", ErrorMessage = "Ücreti 0 veya daha büyük bir sayı olarak, en fazla iki ondalık basamakla girin.")]
        public string Ucret { get; set; } = string.Empty;

        public decimal UcretiOku() => decimal.Parse(Ucret.Replace(',', '.'), CultureInfo.InvariantCulture);
    }
}
