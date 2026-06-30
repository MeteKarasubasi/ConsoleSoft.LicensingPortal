using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using LicensingPortal.Domain.Interfaces;

namespace LicensingPortal.Infrastructure.Licensing;

public sealed class MachineFingerprintService : IMachineFingerprintService
{
    public async Task<string> GetFingerprintAsync(CancellationToken cancellationToken = default)
    {
        var components = await GetComponentsAsync(cancellationToken);
        return components.Hash;
    }

    public Task<FingerprintComponents> GetComponentsAsync(CancellationToken cancellationToken = default)
    {
        var mac = GetMacAddress();
        var machineName = Environment.MachineName;
        var osDescription = RuntimeInformation.OSDescription;
        var architecture = RuntimeInformation.ProcessArchitecture.ToString();

        var combined = $"{mac}|{machineName}|{osDescription}|{architecture}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(combined));
        var hashString = BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();

        return Task.FromResult(new FingerprintComponents
        {
            MacAddress = mac,
            CpuId = $"{architecture}@{machineName}",
            DiskSerialNumber = osDescription,
            Hash = hashString
        });
    }

    private static string? GetMacAddress()
    {
        try
        {
            var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(ni => ni.OperationalStatus == OperationalStatus.Up &&
                             ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .OrderByDescending(ni => ni.Speed)
                .ToList();

            foreach (var ni in interfaces)
            {
                var address = ni.GetPhysicalAddress().ToString();
                if (!string.IsNullOrWhiteSpace(address) && address.Length >= 12)
                    return address;
            }
        }
        catch
        {
            // ignored
        }

        return null;
    }
}
