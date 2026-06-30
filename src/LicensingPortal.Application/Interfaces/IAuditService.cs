namespace LicensingPortal.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(string entityType, string entityId, string action, string? detailsJson = null, string? userName = null, CancellationToken cancellationToken = default);
}
