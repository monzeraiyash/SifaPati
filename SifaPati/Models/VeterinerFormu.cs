using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SifaPati.Models
{
    public class VeterinerFormu
    {
        [Display(Name = "Adı soyadı")]
        [Required(ErrorMessage = "Veteriner hekimin adını ve soyadını girin.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Veteriner hekimin adını ve soyadını girin.")]
        public string AdSoyad { get; set; } = string.Empty;

        public int[] SecilenUzmanliklar { get; set; } = [];
        public int[] SecilenHizmetler { get; set; } = [];

        [BindNever]
        public IReadOnlyList<UzmanlikAlani> UzmanlikSecenekleri { get; set; } = [];

        [BindNever]
        public IReadOnlyList<Hizmet> HizmetSecenekleri { get; set; } = [];
    }
}
