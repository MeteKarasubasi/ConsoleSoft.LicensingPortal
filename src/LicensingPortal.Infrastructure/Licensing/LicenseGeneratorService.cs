using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LicensingPortal.Domain.Interfaces;

namespace LicensingPortal.Infrastructure.Licensing;

public sealed class LicenseGeneratorService : ILicenseGeneratorService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    public Task<string> GenerateLicenseKeyAsync(string productCode, CancellationToken cancellationToken = default)
    {
        // Format: GS-2026-001-ABCD
        var year = DateTime.UtcNow.Year;
        var sequence = new Random().Next(1, 1000).ToString("D3");
        var checksum = GenerateChecksum(productCode, year, sequence);
        var key = $"{productCode.ToUpperInvariant()}-{year}-{sequence}-{checksum}";
        return Task.FromResult(key);
    }

    public Task<string> GenerateLicenseFileAsync(LicenseFilePayload payload, string privateKeyPem, CancellationToken cancellationToken = default)
    {
        var payloadBytes = JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions);

        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem);
        var signature = rsa.SignData(payloadBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        var envelope = new LicenseEnvelope
        {
            Payload = Convert.ToBase64String(payloadBytes),
            Signature = Convert.ToBase64String(signature)
        };

        return Task.FromResult(JsonSerializer.Serialize(envelope, JsonOptions));
    }

    public Task<(string PrivateKeyPem, string PublicKeyPem)> GenerateKeyPairAsync(CancellationToken cancellationToken = default)
    {
        using var rsa = RSA.Create(3072);
        var privateKey = rsa.ExportPkcs8PrivateKeyPem();
        var publicKey = rsa.ExportSubjectPublicKeyInfoPem();
        return Task.FromResult((privateKey, publicKey));
    }

    private static string GenerateChecksum(string productCode, int year, string sequence)
    {
        var input = $"{productCode.ToLowerInvariant()}:{year}:{sequence}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(hash).Replace("-", string.Empty).Substring(0, 4).ToUpperInvariant();
    }

    private sealed class LicenseEnvelope
    {
        public string Payload { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }
}
