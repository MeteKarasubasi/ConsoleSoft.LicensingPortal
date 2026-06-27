namespace LicensingPortal.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PublicKeyPem { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<LicensePolicy> Policies { get; set; } = new List<LicensePolicy>();
    public ICollection<Feature> Features { get; set; } = new List<Feature>();
    public ICollection<Installation> Installations { get; set; } = new List<Installation>();
    public ICollection<License> Licenses { get; set; } = new List<License>();
}
