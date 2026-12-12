using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace SifaPati.Models;

public class KlinikCalismaGunu : IValidatableObject
{
    [Key]
    public DayOfWeek Gun { get; set; }

    [Display(Name = "Açılış saati")]
    public TimeOnly? Acilis { get; set; }

    [Display(Name = "Kapanış saati")]
    public TimeOnly? Kapanis { get; set; }

    public string GunAdi => CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetDayName(Gun);

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Acilis.HasValue != Kapanis.HasValue)
            yield return new ValidationResult("Açılış ve kapanış saatlerini birlikte girin.");
        if (Acilis >= Kapanis)
            yield return new ValidationResult("Kapanış saati açılıştan sonra olmalıdır.");
        if ((Acilis?.Ticks ?? 0) % TimeSpan.TicksPerMinute != 0 || (Kapanis?.Ticks ?? 0) % TimeSpan.TicksPerMinute != 0)
            yield return new ValidationResult("Saatleri saat ve dakika olarak girin.");
    }
}
