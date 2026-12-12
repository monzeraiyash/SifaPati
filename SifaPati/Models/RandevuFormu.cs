using System.ComponentModel.DataAnnotations;

namespace SifaPati.Models
{
    public class RandevuAramasi
    {
        [Display(Name = "Evcil hayvan")]
        [Required(ErrorMessage = "Evcil hayvanınızı seçin.")]
        public int? HayvanId { get; set; }

        [Display(Name = "Hizmet")]
        [Required(ErrorMessage = "Bir hizmet seçin.")]
        public int? HizmetId { get; set; }

        [Display(Name = "Tarih")]
        [Required(ErrorMessage = "Randevu tarihini seçin.")]
        public DateOnly? Tarih { get; set; }
    }

    public class RandevuTalebi : RandevuAramasi
    {
        [Required(ErrorMessage = "Veteriner hekimi seçin.")]
        public int? VeterinerId { get; set; }
        [Required(ErrorMessage = "Başlangıç saatini girin.")]
        public TimeOnly? Saat { get; set; }
        [Required(ErrorMessage = "Hizmet süresini kontrol edip yeniden saat seçin.")]
        public int? GosterilenSure { get; set; }
        [Required(ErrorMessage = "Hizmet ücretini kontrol edip yeniden saat seçin.")]
        public decimal? GosterilenUcret { get; set; }
    }

    public record UygunSaatAraligi(int VeterinerId, string HekimAdi, TimeOnly IlkBaslangic, TimeOnly SonBaslangic);

    public record RandevuAramaSayfasi(RandevuAramasi Secim, List<EvcilHayvan> Hayvanlar, List<Hizmet> Hizmetler,
        List<UygunSaatAraligi> Saatler, bool Arandi, Randevu? Duzenlenen = null);
}
