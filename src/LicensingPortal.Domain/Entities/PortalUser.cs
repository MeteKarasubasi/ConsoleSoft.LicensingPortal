using Microsoft.AspNetCore.Identity;
using LicensingPortal.Domain.Enums;

namespace LicensingPortal.Domain.Entities;

public class PortalUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public PortalUserRole Role { get; set; } = PortalUserRole.Support;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
