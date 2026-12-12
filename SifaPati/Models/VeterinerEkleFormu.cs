using System.ComponentModel.DataAnnotations;

namespace SifaPati.Models
{
    public class VeterinerEkleFormu : VeterinerFormu
    {
        [Display(Name = "Hesabın e-posta adresi")]
        [Required(ErrorMessage = "E-posta adresini girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Eposta { get; set; } = string.Empty;
    }
}
