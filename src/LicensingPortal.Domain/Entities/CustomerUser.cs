namespace LicensingPortal.Domain.Entities;

public class CustomerUser
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public Customer Customer { get; set; } = null!;

    public string FullName => $"{FirstName} {LastName}";
}
