using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LicensingPortal.Domain.Interfaces;

namespace LicensingPortal.Infrastructure.Licensing;

public sealed class LicenseValidatorService : ILicenseValidatorService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<LicenseValidationResult> ValidateLicenseFileAsync(string licenseFileJson, string? machineFingerprint, string publicKeyPem, CancellationToken cancellationToken = default)
    {
        try
        {
            var envelope = JsonSerializer.Deserialize<LicenseEnvelope>(licenseFileJson, JsonOptions);
            if (envelope == null || string.IsNullOrWhiteSpace(envelope.Payload) || string.IsNullOrWhiteSpace(envelope.Signature))
                return Task.FromResult(Invalid("Lisans paketi biçimi geçersiz."));

            var payloadBytes = Convert.FromBase64String(envelope.Payload);
            var signatureBytes = Convert.FromBase64String(envelope.Signature);

            using var rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);
            if (!rsa.VerifyData(payloadBytes, signatureBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
                return Task.FromResult(Invalid("Lisans imzası doğrulanamadı."));

            var payload = JsonSerializer.Deserialize<LicenseFilePayload>(payloadBytes, JsonOptions);
            if (payload == null)
                return Task.FromResult(Invalid("Lisans içeriği geçersiz."));

            if (payload.ExpiresAtUtc <= DateTime.UtcNow)
                return Task.FromResult(Invalid("Lisans süresi dolmuş.", payload));

            if (!string.IsNullOrWhiteSpace(machineFingerprint) &&
                !string.IsNullOrWhiteSpace(payload.MachineFingerprint) &&
                !string.Equals(machineFingerprint, payload.MachineFingerprint, StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(Invalid("Lisans dosyası bu cihaz için üretilmemiş.", payload));

            return Task.FromResult(new LicenseValidationResult
            {
                IsValid = true,
                Message = "Lisans geçerli.",
                Payload = payload
            });
        }
        catch (Exception ex) when (ex is JsonException or FormatException or CryptographicException)
        {
            return Task.FromResult(Invalid("Lisans paketi okunamadı veya bozuk."));
        }
    }

    public Task<bool> IsLicenseKeyValidAsync(string licenseKey, CancellationToken cancellationToken = default)
    {
        // Sunucu tarafında repository ile kontrol edilecek. Burada sadece format kontrolü.
        if (string.IsNullOrWhiteSpace(licenseKey) || licenseKey.Length < 10)
            return Task.FromResult(false);

        return Task.FromResult(true);
    }

    private static LicenseValidationResult Invalid(string message, LicenseFilePayload? payload = null) => new()
    {
        IsValid = false,
        Message = message,
        Payload = payload
    };

    private sealed class LicenseEnvelope
    {
        public string Payload { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }
}
