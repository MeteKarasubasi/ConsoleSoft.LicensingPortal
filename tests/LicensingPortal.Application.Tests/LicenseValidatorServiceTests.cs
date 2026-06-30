using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure.Licensing;

namespace LicensingPortal.Application.Tests;

public class LicenseValidatorServiceTests
{
    private readonly ILicenseGeneratorService _generator = new LicenseGeneratorService();
    private readonly ILicenseValidatorService _validator = new LicenseValidatorService();

    [Fact]
    public async Task ValidateLicenseFileAsync_ValidFile_ReturnsValid()
    {
        var (privateKey, publicKey) = await _generator.GenerateKeyPairAsync();
        var payload = CreatePayload("fp123");
        var file = await _generator.GenerateLicenseFileAsync(payload, privateKey);

        var result = await _validator.ValidateLicenseFileAsync(file, "fp123", publicKey);

        Assert.True(result.IsValid);
        Assert.Equal("Lisans geçerli.", result.Message);
        Assert.NotNull(result.Payload);
    }

    [Fact]
    public async Task ValidateLicenseFileAsync_ExpiredFile_ReturnsInvalid()
    {
        var (privateKey, publicKey) = await _generator.GenerateKeyPairAsync();
        var payload = CreatePayload("fp123", expiresAt: DateTime.UtcNow.AddDays(-1));
        var file = await _generator.GenerateLicenseFileAsync(payload, privateKey);

        var result = await _validator.ValidateLicenseFileAsync(file, "fp123", publicKey);

        Assert.False(result.IsValid);
        Assert.Equal("Lisans süresi dolmuş.", result.Message);
    }

    [Fact]
    public async Task ValidateLicenseFileAsync_WrongFingerprint_ReturnsInvalid()
    {
        var (privateKey, publicKey) = await _generator.GenerateKeyPairAsync();
        var payload = CreatePayload("fp123");
        var file = await _generator.GenerateLicenseFileAsync(payload, privateKey);

        var result = await _validator.ValidateLicenseFileAsync(file, "fp999", publicKey);

        Assert.False(result.IsValid);
        Assert.Equal("Lisans dosyası bu cihaz için üretilmemiş.", result.Message);
    }

    [Fact]
    public async Task ValidateLicenseFileAsync_TamperedFile_ReturnsInvalid()
    {
        var (privateKey, publicKey) = await _generator.GenerateKeyPairAsync();
        var payload = CreatePayload("fp123");
        var file = await _generator.GenerateLicenseFileAsync(payload, privateKey);
        var tampered = file.Replace("payload", "tampered");

        var result = await _validator.ValidateLicenseFileAsync(tampered, "fp123", publicKey);

        Assert.False(result.IsValid);
    }

    private static LicenseFilePayload CreatePayload(string fingerprint, DateTime? expiresAt = null)
    {
        return new LicenseFilePayload
        {
            LicenseId = "GS-2026-001-ABCD",
            ProductId = "glassoft",
            CustomerName = "Test A.Ş.",
            InstallationId = Guid.NewGuid().ToString("N"),
            MachineFingerprint = fingerprint,
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = expiresAt ?? DateTime.UtcNow.AddYears(1),
            MaxUsers = 10,
            MaxMachines = 5,
            Modules = new List<string> { "Customers", "Sales" }
        };
    }
}
