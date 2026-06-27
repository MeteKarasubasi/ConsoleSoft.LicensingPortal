using LicensingPortal.Domain.Common;
using LicensingPortal.Domain.Enums;

namespace LicensingPortal.Domain.Entities;

public class License : BaseEntity
{
    public string LicenseKey { get; set; } = string.Empty;
    public int InstallationId { get; set; }
    public int LicensePolicyId { get; set; }
    public LicenseStatus Status { get; set; } = LicenseStatus.Active;
    public DateTime IssuedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; }
    public int MaxUsers { get; set; }
    public int MaxMachines { get; set; }
    public string ModulesJson { get; set; } = "[]";
    public string LicenseFileJson { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public Installation Installation { get; set; } = null!;
    public LicensePolicy LicensePolicy { get; set; } = null!;
    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
    public ICollection<LicenseHistory> History { get; set; } = new List<LicenseHistory>();
    public ICollection<ActivationLog> ActivationLogs { get; set; } = new List<ActivationLog>();
}
