using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SifaPati.Services;

namespace SifaPati.Models
{
    public class EvcilHayvanFormu : IValidatableObject
    {
        [Display(Name = "Hayvanın adı")]
        [Required(ErrorMessage = "Hayvanın adını girin.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Hayvanın adını girin.")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Tür")]
        [Required(ErrorMessage = "Hayvanın türünü girin.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Hayvanın türünü girin.")]
        public string Tur { get; set; } = string.Empty;

        [Display(Name = "Irk")]
        [Required(ErrorMessage = "Hayvanın ırkını girin.")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Hayvanın ırkını girin.")]
        public string Irk { get; set; } = string.Empty;

        [Display(Name = "Doğum tarihi")]
        [Required(ErrorMessage = "Doğum tarihini girin.")]
        public DateOnly? DogumTarihi { get; set; }

        [BindNever]
        public DateOnly? IlkAsiTarihi { get; set; }

        public const string IlkAsiHatasi = "Doğum tarihi ilk aşı tarihinden sonra olamaz.";

        [Display(Name = "Ağırlık (kg)")]
        [Required(ErrorMessage = "Hayvanın ağırlığını girin.")]
        [RegularExpression(@"(?=.*[1-9])[0-9]{1,7}([,.][0-9]{1,3})?",
            ErrorMessage = "Ağırlığı kilogram olarak, sıfırdan büyük ve en fazla üç ondalık basamakla girin.")]
        public string Kilo { get; set; } = string.Empty;

        public decimal KiloyuOku() => decimal.Parse(Kilo.Replace(',', '.'), CultureInfo.InvariantCulture);

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DogumTarihi > KlinikSaati.Bugun)
                yield return new ValidationResult("Doğum tarihi gelecekte olamaz.", [nameof(DogumTarihi)]);
        }
    }
}
