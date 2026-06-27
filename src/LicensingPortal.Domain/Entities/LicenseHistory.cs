using LicensingPortal.Domain.Common;
using LicensingPortal.Domain.Enums;

namespace LicensingPortal.Domain.Entities;

public class LicenseHistory : BaseEntity
{
    public int LicenseId { get; set; }
    public LicenseAction Action { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string Notes { get; set; } = string.Empty;

    public License License { get; set; } = null!;
}
