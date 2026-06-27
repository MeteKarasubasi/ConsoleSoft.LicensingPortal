using LicensingPortal.Domain.Common;

namespace LicensingPortal.Domain.Entities;

public class Machine : BaseEntity
{
    public int LicenseId { get; set; }
    public string Fingerprint { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string OsInfo { get; set; } = string.Empty;
    public DateTime ActivatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastSeenAt { get; set; }
    public bool IsActive { get; set; } = true;

    public License License { get; set; } = null!;
}
