using System.ComponentModel.DataAnnotations;

namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class ApiKeyCreateViewModel
{
    public static readonly IReadOnlyList<ApiKeyScopeOption> AvailableScopes =
    [
        new("licenses:activate", "Lisans aktivasyonu", "GlassSoft cihaz aktivasyonu ve lisans dosyası üretimi için gerekli."),
        new("licenses:validate", "Lisans doğrulama", "Aktif lisans ve kayıtlı cihaz kontrolü için gerekli."),
        new("licenses:read", "Lisans okuma", "Lisans durumunu ve temel lisans bilgilerini okuma yetkisi."),
        new("licenses:write", "Lisans yazma", "Gelecekteki yönetim/otomasyon işlemleri için ayrılmış yazma yetkisi.")
    ];

    [Required]
    [StringLength(100)]
    [Display(Name = "Ad")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Yetkiler")]
    public List<string> SelectedScopes { get; set; } = ["licenses:activate", "licenses:validate"];

    [Display(Name = "Geçerlilik Bitişi")]
    public DateTime? ExpiresAt { get; set; }
}

public sealed record ApiKeyScopeOption(string Value, string Label, string Description);

public sealed record ApiKeyCreatedViewModel(
    string Name,
    string PlainTextKey,
    string KeyPrefix,
    string Scopes,
    DateTime? ExpiresAt);
