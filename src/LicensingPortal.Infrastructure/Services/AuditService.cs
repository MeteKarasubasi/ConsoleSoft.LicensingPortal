using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace LicensingPortal.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task LogAsync(string entityType, string entityId, string action, string? detailsJson = null, string? userName = null, CancellationToken cancellationToken = default)
    {
        var user = userName ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name)
            ?? _httpContextAccessor.HttpContext?.User?.Identity?.Name
            ?? "system";

        var log = new AuditLog
        {
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            UserName = user,
            Timestamp = DateTime.UtcNow,
            DetailsJson = detailsJson ?? string.Empty
        };

        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
