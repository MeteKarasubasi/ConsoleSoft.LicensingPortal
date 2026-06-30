using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure.Licensing;

namespace LicensingPortal.Application.Tests;

public class MachineFingerprintServiceTests
{
    private readonly IMachineFingerprintService _fingerprintService = new MachineFingerprintService();

    [Fact]
    public async Task GetFingerprintAsync_ReturnsNonEmptyHash()
    {
        var fingerprint = await _fingerprintService.GetFingerprintAsync();

        Assert.NotNull(fingerprint);
        Assert.Equal(64, fingerprint.Length); // SHA256 hex = 64 chars
        Assert.All(fingerprint, c => Assert.True(char.IsDigit(c) || (c >= 'a' && c <= 'f')));
    }

    [Fact]
    public async Task GetComponentsAsync_ReturnsConsistentHash()
    {
        var components = await _fingerprintService.GetComponentsAsync();

        Assert.NotNull(components);
        Assert.NotNull(components.Hash);
        Assert.Equal(64, components.Hash.Length);
    }
}
