namespace LicensingPortal.Domain.Entities;

public class Installation
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CustomerId { get; set; }
    public string InstallationId { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string? Environment { get; set; }
    public string? HardwareFingerprint { get; set; }
    public string? IpAddress { get; set; }
    public DateTime? LastCheckInAt { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public ICollection<License> Licenses { get; set; } = new List<License>();
}
