using LicensingPortal.Domain.Common;

namespace LicensingPortal.Domain.Entities;

public class RenewalRequest : BaseEntity
{
    public int LicenseId { get; set; }
    public int CustomerId { get; set; }
    public int RequestedYears { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    public string Notes { get; set; } = string.Empty;
    public DateTime? ProcessedAt { get; set; }

    public License License { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}
