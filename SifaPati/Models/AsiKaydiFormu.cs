using System.ComponentModel.DataAnnotations;

namespace SifaPati.Models
{
    public class AsiKaydiFormu
    {
        public const string DogumTarihiHatasi = "Aşının yapıldığı tarih hayvanın doğum tarihinden önce olamaz.";

        [Display(Name = "Aşı adı")]
        [Required(ErrorMessage = "Aşı adını girin.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Aşı adını girin.")]
        public string AsiAdi { get; set; } = string.Empty;

        [Display(Name = "Yapıldığı tarih")]
        [Required(ErrorMessage = "Aşının yapıldığı tarihi girin.")]
        public DateOnly? YapildigiTarih { get; set; }

        [Display(Name = "Sonraki doz tarihi")]
        [Required(ErrorMessage = "Sonraki doz tarihini girin.")]
        public DateOnly? SonrakiDozTarihi { get; set; }
    }

    public record AsiKayitlariSayfasi(EvcilHayvan Hayvan, AsiKaydiFormu Form, int? DuzenlenenId);
}
