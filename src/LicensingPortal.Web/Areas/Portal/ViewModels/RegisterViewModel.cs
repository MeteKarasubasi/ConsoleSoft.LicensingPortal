using System.ComponentModel.DataAnnotations;

namespace LicensingPortal.Web.Areas.Portal.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "E-posta gereklidir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre gereklidir.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Şifre (Tekrar)")]
    [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lisans anahtarı gereklidir.")]
    [Display(Name = "Lisans Anahtarı")]
    public string LicenseKey { get; set; } = string.Empty;

    [Display(Name = "Ad")]
    public string? FirstName { get; set; }

    [Display(Name = "Soyad")]
    public string? LastName { get; set; }
}
