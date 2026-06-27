using LicensingPortal.Domain.Enums;

namespace LicensingPortal.Domain.Entities;

public class LicensePolicy
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public LicenseType Type { get; set; } = LicenseType.Subscription;
    public int DefaultValidityDays { get; set; }
    public int? DefaultMaxUsers { get; set; }
    public int? DefaultMaxMachines { get; set; }
    public string AllowedFeaturesJson { get; set; } = "[]";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
    public ICollection<License> Licenses { get; set; } = new List<License>();
}
