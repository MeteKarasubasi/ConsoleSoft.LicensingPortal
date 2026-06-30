namespace LicensingPortal.Domain.Interfaces;

public interface ILicenseValidatorService
{
    /// <summary>
    /// İmzalı lisans dosyasını doğrular ve payload'ı döndürür.
    /// </summary>
    Task<LicenseValidationResult> ValidateLicenseFileAsync(string licenseFileJson, string? machineFingerprint, string publicKeyPem, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lisans key'in sunucuda geçerli olup olmadığını kontrol eder.
    /// </summary>
    Task<bool> IsLicenseKeyValidAsync(string licenseKey, CancellationToken cancellationToken = default);
}

public class LicenseValidationResult
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
    public LicenseFilePayload? Payload { get; set; }
}
