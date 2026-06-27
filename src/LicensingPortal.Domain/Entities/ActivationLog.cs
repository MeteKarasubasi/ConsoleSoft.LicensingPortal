using LicensingPortal.Domain.Common;

namespace LicensingPortal.Domain.Entities;

public class ActivationLog : BaseEntity
{
    public int LicenseId { get; set; }
    public string? MachineFingerprint { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public License License { get; set; } = null!;
}
