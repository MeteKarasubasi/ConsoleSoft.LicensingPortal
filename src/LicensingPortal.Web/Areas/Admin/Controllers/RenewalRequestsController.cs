using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.LicenseOperations)]
[EnableRateLimiting("Admin")]
public class RenewalRequestsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;
    private readonly IWebhookDispatcher _webhookDispatcher;

    public RenewalRequestsController(
        ApplicationDbContext context,
        IAuditService auditService,
        IWebhookDispatcher webhookDispatcher)
    {
        _context = context;
        _auditService = auditService;
        _webhookDispatcher = webhookDispatcher;
    }

    public async Task<IActionResult> Index(string? status = null)
    {
        var query = _context.RenewalRequests
            .AsNoTracking()
            .Include(r => r.Customer)
            .Include(r => r.License)
            .ThenInclude(l => l.Installation)
            .ThenInclude(i => i.Product)
            .Where(r => !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var requests = await query
            .OrderBy(r => r.Status == "Pending" ? 0 : 1)
            .ThenByDescending(r => r.CreatedAt)
            .ToListAsync();

        ViewBag.Status = status;
        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await _context.RenewalRequests
            .Include(r => r.Customer)
            .Include(r => r.License)
            .ThenInclude(l => l.LicensePolicy)
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);

        if (request == null)
        {
            return NotFound();
        }

        if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "Sadece bekleyen talepler onaylanabilir.";
            return RedirectToAction(nameof(Index));
        }

        var license = request.License;
        var oldExpiresAt = license.ExpiresAtUtc;
        var baseDate = license.ExpiresAtUtc > DateTime.UtcNow ? license.ExpiresAtUtc : DateTime.UtcNow;

        license.ExpiresAtUtc = baseDate.AddYears(request.RequestedYears);
        license.Status = LicenseStatus.Active;
        license.UpdatedAt = DateTime.UtcNow;

        request.Status = "Approved";
        request.ProcessedAt = DateTime.UtcNow;
        request.Notes = string.IsNullOrWhiteSpace(request.Notes)
            ? "Talep onaylandı ve lisans yenilendi."
            : request.Notes;
        request.UpdatedAt = DateTime.UtcNow;

        _context.LicenseHistories.Add(new LicenseHistory
        {
            LicenseId = license.Id,
            Action = LicenseAction.Renew,
            PerformedBy = User.Identity?.Name ?? "system",
            OldValue = $"{{\"expiresAtUtc\":\"{oldExpiresAt:O}\"}}",
            NewValue = $"{{\"expiresAtUtc\":\"{license.ExpiresAtUtc:O}\",\"requestedYears\":{request.RequestedYears}}}",
            Notes = $"Müşteri yenileme talebi #{request.Id} onaylandı."
        });

        _context.ActivationLogs.Add(new ActivationLog
        {
            LicenseId = license.Id,
            Action = "RenewalRequestApproved",
            Success = true,
            Message = $"Yenileme talebi onaylandı: {request.RequestedYears} yıl.",
            Timestamp = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        await _webhookDispatcher.DispatchAsync("license.renewed", new
        {
            request.Id,
            request.RequestedYears,
            request.Customer.Name,
            license.LicenseKey,
            OldExpiresAtUtc = oldExpiresAt,
            license.ExpiresAtUtc
        });

        await _auditService.LogAsync(nameof(RenewalRequest), request.Id.ToString(), "Approve",
            $"{{\"licenseId\":{license.Id},\"requestedYears\":{request.RequestedYears},\"expiresAtUtc\":\"{license.ExpiresAtUtc:O}\"}}");

        TempData["SuccessMessage"] = "Yenileme talebi onaylandı ve lisans süresi uzatıldı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? notes)
    {
        var request = await _context.RenewalRequests
            .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);

        if (request == null)
        {
            return NotFound();
        }

        if (!string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "Sadece bekleyen talepler reddedilebilir.";
            return RedirectToAction(nameof(Index));
        }

        request.Status = "Rejected";
        request.ProcessedAt = DateTime.UtcNow;
        request.UpdatedAt = DateTime.UtcNow;
        request.Notes = string.IsNullOrWhiteSpace(notes) ? "Talep reddedildi." : notes.Trim();

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(RenewalRequest), request.Id.ToString(), "Reject",
            $"{{\"notes\":\"{request.Notes}\"}}");

        TempData["SuccessMessage"] = "Yenileme talebi reddedildi.";
        return RedirectToAction(nameof(Index));
    }
}
