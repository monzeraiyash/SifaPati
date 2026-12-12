using System.ComponentModel.DataAnnotations;

namespace SifaPati.Models
{
    public class MusaitlikFormu
    {
        [Display(Name = "Gün")]
        [Required(ErrorMessage = "Haftanın gününü seçin.")]
        public DayOfWeek? Gun { get; set; }

        [Display(Name = "Başlangıç saati")]
        [Required(ErrorMessage = "Başlangıç saatini girin.")]
        public TimeOnly? Baslangic { get; set; }

        [Display(Name = "Bitiş saati")]
        [Required(ErrorMessage = "Bitiş saatini girin.")]
        public TimeOnly? Bitis { get; set; }
    }

    public record VeterinerTakvimi(int VeterinerId, string AdSoyad, List<VeterinerMusaitligi> Araliklar);

    public record MusaitlikSayfasi(VeterinerTakvimi Takvim, MusaitlikFormu Form, int? DuzenlenenId);
}
