using LicensingPortal.Domain.Enums;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Admin.ViewModels;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.AdminAccess)]
[EnableRateLimiting("Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        var thirtyDaysLater = now.AddDays(30);

        var activeLicenses = await _context.Licenses
            .CountAsync(l => l.Status == LicenseStatus.Active && !l.IsDeleted);

        var totalCustomers = await _context.Customers.CountAsync();

        var activeInstallations = await _context.Installations.CountAsync(i => i.IsActive);

        var activeProducts = await _context.Products.CountAsync(p => p.IsActive);

        var expiringLicenses = await _context.Licenses
            .CountAsync(l => l.Status == LicenseStatus.Active && !l.IsDeleted &&
                             l.ExpiresAtUtc <= thirtyDaysLater && l.ExpiresAtUtc >= now);

        var pendingRenewalRequests = await _context.RenewalRequests
            .CountAsync(r => r.Status == "Pending" && !r.IsDeleted);

        var recentActivations = await _context.ActivationLogs
            .AsNoTracking()
            .Where(a => a.Success)
            .OrderByDescending(a => a.Timestamp)
            .Take(5)
            .Include(a => a.License)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            ActiveLicenses = activeLicenses,
            TotalCustomers = totalCustomers,
            ActiveInstallations = activeInstallations,
            ActiveProducts = activeProducts,
            ExpiringLicenses = expiringLicenses,
            PendingRenewalRequests = pendingRenewalRequests,
            RecentActivations = recentActivations
        };

        return View(model);
    }
}
