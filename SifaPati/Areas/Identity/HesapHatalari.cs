using Microsoft.AspNetCore.Identity;

namespace SifaPati.Areas.Identity;

public sealed class HesapHatalari : IdentityErrorDescriber
{
    private static IdentityError Hata(string kod, string aciklama) => new() { Code = kod, Description = aciklama };

    public override IdentityError DefaultError() =>
        Hata(nameof(DefaultError), "Hesap işlemi tamamlanamadı.");

    public override IdentityError ConcurrencyFailure() =>
        Hata(nameof(ConcurrencyFailure), "Hesap başka bir işlemde güncellendi. Lütfen yeniden deneyin.");

    public override IdentityError PasswordMismatch() =>
        Hata(nameof(PasswordMismatch), "Mevcut parola hatalı.");

    public override IdentityError InvalidToken() =>
        Hata(nameof(InvalidToken), "Doğrulama bağlantısı geçersiz veya süresi dolmuş.");

    public override IdentityError RecoveryCodeRedemptionFailed() =>
        Hata(nameof(RecoveryCodeRedemptionFailed), "Kurtarma kodu geçersiz veya daha önce kullanılmış.");

    public override IdentityError LoginAlreadyAssociated() =>
        Hata(nameof(LoginAlreadyAssociated), "Bu giriş yöntemi başka bir hesaba bağlı.");

    public override IdentityError InvalidUserName(string? userName) =>
        Hata(nameof(InvalidUserName), "Kullanıcı adı geçersiz.");

    public override IdentityError InvalidEmail(string? email) =>
        Hata(nameof(InvalidEmail), "Geçerli bir e-posta adresi girin.");

    public override IdentityError DuplicateUserName(string userName) =>
        Hata(nameof(DuplicateUserName), "Bu e-posta adresiyle kayıtlı bir hesap zaten var.");

    public override IdentityError DuplicateEmail(string email) =>
        Hata(nameof(DuplicateEmail), "Bu e-posta adresiyle kayıtlı bir hesap zaten var.");

    public override IdentityError UserAlreadyHasPassword() =>
        Hata(nameof(UserAlreadyHasPassword), "Hesap için zaten bir parola belirlenmiş.");

    public override IdentityError PasswordTooShort(int length) =>
        Hata(nameof(PasswordTooShort), $"Parola en az {length} karakter olmalıdır.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Hata(nameof(PasswordRequiresNonAlphanumeric), "Parolada en az bir özel karakter bulunmalıdır.");

    public override IdentityError PasswordRequiresDigit() =>
        Hata(nameof(PasswordRequiresDigit), "Parolada en az bir rakam bulunmalıdır.");

    public override IdentityError PasswordRequiresLower() =>
        Hata(nameof(PasswordRequiresLower), "Parolada en az bir küçük harf bulunmalıdır.");

    public override IdentityError PasswordRequiresUpper() =>
        Hata(nameof(PasswordRequiresUpper), "Parolada en az bir büyük harf bulunmalıdır.");

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Hata(nameof(PasswordRequiresUniqueChars), $"Parolada en az {uniqueChars} farklı karakter bulunmalıdır.");
}
