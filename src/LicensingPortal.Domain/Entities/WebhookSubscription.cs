namespace LicensingPortal.Domain.Entities;

public class WebhookSubscription
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Events { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
