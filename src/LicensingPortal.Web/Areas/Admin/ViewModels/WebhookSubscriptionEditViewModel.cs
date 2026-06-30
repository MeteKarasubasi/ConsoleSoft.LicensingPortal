using System.ComponentModel.DataAnnotations;

namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class WebhookSubscriptionEditViewModel
{
    public static readonly IReadOnlyList<WebhookEventOption> AvailableEvents =
    [
        new("*", "Tüm olaylar", "Sistemde yayınlanan tüm webhook olaylarını gönderir."),
        new("license.activated", "Lisans aktivasyonu", "Bir lisans müşteri cihazında başarıyla aktive edildiğinde gönderilir."),
        new("license.renewed", "Lisans yenilendi", "Admin lisansı uzattığında veya yenilediğinde gönderilir."),
        new("renewal.requested", "Yenileme talebi", "Müşteri portalından yeni yenileme talebi oluşturulduğunda gönderilir."),
        new("machine.deactivated", "Cihaz pasifleştirildi", "Bir cihaz admin tarafından pasifleştirildiğinde gönderilir."),
        new("machine.deleted", "Cihaz silindi", "Bir cihaz kaydı admin tarafından silindiğinde gönderilir.")
    ];

    public int Id { get; set; }

    [Required]
    [StringLength(500)]
    [Url]
    [Display(Name = "Webhook URL")]
    public string Url { get; set; } = string.Empty;

    [Display(Name = "Olaylar")]
    public List<string> SelectedEvents { get; set; } = ["license.activated", "license.renewed"];

    public string Events { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "İmza Sırrı")]
    public string Secret { get; set; } = string.Empty;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}

public sealed record WebhookEventOption(string Value, string Label, string Description);
