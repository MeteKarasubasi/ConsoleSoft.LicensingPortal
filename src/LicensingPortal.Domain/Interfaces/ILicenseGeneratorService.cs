namespace LicensingPortal.Domain.Interfaces;

public interface ILicenseGeneratorService
{
    /// <summary>
    /// Belirtilen ürün kodu için benzersiz lisans key üretir.
    /// </summary>
    Task<string> GenerateLicenseKeyAsync(string productCode, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lisans payload'ını RSA ile imzalayarak lisans dosyası (JSON) üretir.
    /// </summary>
    Task<string> GenerateLicenseFileAsync(LicenseFilePayload payload, string privateKeyPem, CancellationToken cancellationToken = default);

    /// <summary>
    /// Geliştirme/test için RSA anahtar çifti üretir.
    /// </summary>
    Task<(string PrivateKeyPem, string PublicKeyPem)> GenerateKeyPairAsync(CancellationToken cancellationToken = default);
}

public class LicenseFilePayload
{
    public string LicenseId { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string InstallationId { get; set; } = string.Empty;
    public string? MachineFingerprint { get; set; }
    public DateTime IssuedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public int MaxUsers { get; set; }
    public int MaxMachines { get; set; }
    public List<string> Modules { get; set; } = new();
}
