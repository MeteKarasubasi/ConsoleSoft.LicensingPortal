namespace LicensingPortal.Application.DTOs;

public class LicenseActivationRequest
{
    public string LicenseKey { get; set; } = string.Empty;
    public string InstallationId { get; set; } = string.Empty;
    public string MachineFingerprint { get; set; } = string.Empty;
    public string? MachineName { get; set; }
    public string? OsInfo { get; set; }
}

public class LicenseActivationResponse
{
    public bool IsValid { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? LicenseFile { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime? ExpiresAtUtc { get; set; }
    public int? MaxUsers { get; set; }
    public int? MaxMachines { get; set; }
    public List<string> Modules { get; set; } = new();
}

public class LicenseValidationRequest
{
    public string LicenseKey { get; set; } = string.Empty;
    public string MachineFingerprint { get; set; } = string.Empty;
}

public class LicenseValidationResponse
{
    public bool IsValid { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime? ExpiresAtUtc { get; set; }
    public int? MaxUsers { get; set; }
    public int? MaxMachines { get; set; }
    public List<string> Modules { get; set; } = new();
}
