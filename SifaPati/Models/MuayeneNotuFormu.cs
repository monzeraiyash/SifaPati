using System.ComponentModel.DataAnnotations;

namespace SifaPati.Models
{
    public class MuayeneNotuFormu
    {
        [Display(Name = "Muayene notu")]
        [Required(ErrorMessage = "Muayene notunu girin.")]
        [RegularExpression(@"[\s\S]*\S[\s\S]*", ErrorMessage = "Muayene notunu girin.")]
        public string? Not { get; set; }

        [Required(ErrorMessage = "Sayfayı yenileyip tekrar deneyin.")]
        public int? Surum { get; set; }
    }

    public record MuayeneNotuSayfasi(Randevu Randevu, MuayeneNotuFormu Form);
}
