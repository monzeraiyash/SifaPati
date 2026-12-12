using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SifaPati.Areas.Identity;

// Yerleşik Identity sayfaları bazı işlem sonuçlarını doğrudan İngilizce metin olarak döndürür.
public sealed class HesapBildirimleri : IPageFilter
{
    public static (string Metin, bool Hata) Durum(string mesaj) => mesaj switch
    {
        "Thank you for confirming your email." => ("E-posta adresiniz onaylandı.", false),
        "Error confirming your email." => ("E-posta adresiniz onaylanamadı.", true),
        "Error changing email." => ("E-posta adresiniz değiştirilemedi.", true),
        "Error changing user name." => ("Kullanıcı adınız değiştirilemedi.", true),
        "Thank you for confirming your email change." => ("Yeni e-posta adresiniz onaylandı.", false),
        "Your profile has been updated" => ("Profiliniz güncellendi.", false),
        "Unexpected error when trying to set phone number." => ("Telefon numaranız güncellenemedi.", true),
        "Your email is unchanged." => ("E-posta adresiniz aynı kaldı.", false),
        "Verification email sent. Please check your email." => ("Doğrulama bağlantısı için e-postanızı kontrol edin.", false),
        "Confirmation link to change email sent. Please check your email." => ("Değişikliği onaylamak için yeni e-posta adresinizi kontrol edin.", false),
        "Your password has been changed." => ("Parolanız değiştirildi.", false),
        "Your password has been set." => ("Parolanız kaydedildi.", false),
        "2fa has been disabled. You can reenable 2fa when you setup an authenticator app" => ("İki adımlı doğrulama kapatıldı. Doğrulama uygulamasını kurarak yeniden açabilirsiniz.", false),
        "The current browser has been forgotten. When you login again from this browser you will be prompted for your 2fa code." => ("Bu tarayıcı unutuldu. Bir sonraki girişte doğrulama kodu istenecek.", false),
        "Your authenticator app has been verified." => ("Doğrulama uygulamanız etkinleştirildi.", false),
        "Your authenticator app key has been reset, you will need to configure your authenticator app using the new key." => ("Doğrulama anahtarınız sıfırlandı. Yeni anahtarla uygulamanızı tekrar kurun.", false),
        "You have generated new recovery codes." => ("Yeni kurtarma kodlarınız oluşturuldu.", false),
        "The external login was added." => ("Hesap bağlantısı eklendi.", false),
        "The external login was not added. External logins can only be associated with one account." => ("Bağlantı eklenemedi. Bu giriş yöntemi yalnızca bir hesaba bağlanabilir.", true),
        "The external login was removed." => ("Hesap bağlantısı kaldırıldı.", false),
        "The external login was not removed." => ("Hesap bağlantısı kaldırılamadı.", true),
        _ => (mesaj, false)
    };

    public void OnPageHandlerSelected(PageHandlerSelectedContext context) { }
    public void OnPageHandlerExecuting(PageHandlerExecutingContext context) { }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
    {
        foreach (var alan in context.ModelState.Values)
        {
            for (var i = 0; i < alan.Errors.Count; i++)
            {
                var metin = alan.Errors[i].ErrorMessage switch
                {
                    "Invalid login attempt." => "Giriş yapılamadı. E-posta adresinizi, parolanızı ve hesap onayınızı kontrol edin.",
                    "Incorrect password." => "Parola hatalı.",
                    "Invalid authenticator code." or "Verification code is invalid." => "Doğrulama kodu geçersiz.",
                    "Invalid recovery code entered." => "Kurtarma kodu geçersiz.",
                    "Verification email sent. Please check your email." => "Doğrulama bağlantısı için e-postanızı kontrol edin.",
                    "Error loading external login information." or "Error loading external login information during confirmation." => "Harici hesap bilgileri alınamadı.",
                    var mesaj when mesaj.StartsWith("Error from external provider:", StringComparison.Ordinal) => "Harici giriş sağlayıcısı isteği tamamlayamadı.",
                    _ => null
                };
                if (metin != null) alan.Errors[i] = new ModelError(metin);
            }
        }

        if (context.Result is BadRequestObjectResult { Value: "A code must be supplied for password reset." } hatali)
            hatali.Value = "Parolayı sıfırlamak için geçerli bir bağlantı kullanın.";
        if (context.Result is NotFoundObjectResult { Value: string mesajMetni } bulunamadi
            && mesajMetni.StartsWith("Unable to load user with", StringComparison.Ordinal))
            bulunamadi.Value = "Kullanıcı hesabı bulunamadı.";
    }
}
