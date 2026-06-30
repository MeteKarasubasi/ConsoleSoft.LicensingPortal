using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure.Licensing;

namespace LicensingPortal.Application.Tests;

public class LicenseGeneratorServiceTests
{
    private readonly ILicenseGeneratorService _generator = new LicenseGeneratorService();

    [Fact]
    public async Task GenerateLicenseKeyAsync_ReturnsValidFormat()
    {
        var key = await _generator.GenerateLicenseKeyAsync("glassoft");

        Assert.NotNull(key);
        Assert.Matches(@"^GLASSOFT-\d{4}-\d{3}-[A-Z0-9]{4}$", key);
    }

    [Fact]
    public async Task GenerateKeyPairAsync_ReturnsPrivateAndPublicKeys()
    {
        var (privateKey, publicKey) = await _generator.GenerateKeyPairAsync();

        Assert.NotNull(privateKey);
        Assert.NotNull(publicKey);
        Assert.Contains("BEGIN PRIVATE KEY", privateKey);
        Assert.Contains("BEGIN PUBLIC KEY", publicKey);
    }

    [Fact]
    public async Task GenerateLicenseFileAsync_ReturnsSignedFile()
    {
        var (privateKey, publicKey) = await _generator.GenerateKeyPairAsync();
        var payload = new LicenseFilePayload
        {
            LicenseId = "GS-2026-001-ABCD",
            ProductId = "glassoft",
            CustomerName = "Test A.Ş.",
            InstallationId = Guid.NewGuid().ToString("N"),
            MachineFingerprint = "abc123",
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddYears(1),
            MaxUsers = 10,
            MaxMachines = 5,
            Modules = new List<string> { "Customers", "Sales" }
        };

        var file = await _generator.GenerateLicenseFileAsync(payload, privateKey);

        Assert.NotNull(file);
        Assert.Contains("payload", file);
        Assert.Contains("signature", file);
    }
}
