using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity.UI.V5.Pages.Account.Internal;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace SifaPati.Areas.Identity;

// Identity'nin form kuralları hem sunucuda hem de istemcide aynı metinleri kullanır.
public sealed class HesapDogrulamaMetinleri : IValidationMetadataProvider
{
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        if (context.Key.ContainerType?.Assembly != typeof(LoginModel).Assembly) return;

        foreach (var kural in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
        {
            kural.ErrorMessage = kural switch
            {
                RequiredAttribute => "Bu alan zorunludur.",
                EmailAddressAttribute => "Geçerli bir e-posta adresi girin.",
                PhoneAttribute => "Geçerli bir telefon numarası girin.",
                CompareAttribute => "Parolalar eşleşmiyor.",
                StringLengthAttribute => "Bu alan {2} ile {1} karakter arasında olmalıdır.",
                _ => kural.ErrorMessage
            };
        }
    }
}
