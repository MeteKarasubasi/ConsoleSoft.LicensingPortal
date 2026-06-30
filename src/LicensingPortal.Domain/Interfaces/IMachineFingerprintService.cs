namespace LicensingPortal.Domain.Interfaces;

public interface IMachineFingerprintService
{
    /// <summary>
    /// Cihaz için benzersiz parmak izi üretir.
    /// </summary>
    Task<string> GetFingerprintAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Parmak izinin oluşturulduğu bileşenleri döndürür (debug için).
    /// </summary>
    Task<FingerprintComponents> GetComponentsAsync(CancellationToken cancellationToken = default);
}

public class FingerprintComponents
{
    public string? CpuId { get; set; }
    public string? DiskSerialNumber { get; set; }
    public string? MacAddress { get; set; }
    public string Hash { get; set; } = string.Empty;
}
